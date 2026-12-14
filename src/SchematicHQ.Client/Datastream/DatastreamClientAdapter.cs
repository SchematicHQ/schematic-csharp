using Microsoft.Extensions.Logging;
using SchematicHQ.Client.RulesEngine;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SchematicHQ.Client;
using SchematicHQ.Client.Core;
using System.Net.WebSockets;
// Disambiguate from SchematicHQ.Client.LogLevel — this file's adapter
// implements Microsoft.Extensions.Logging.ILogger and needs MS's enum.
using MsLogLevel = Microsoft.Extensions.Logging.LogLevel;
using SchematicHQ.Client.Cache;

namespace SchematicHQ.Client.Datastream
{
  /// <summary>
  /// Client adapter for interfacing with the Schematic class
  /// </summary>
  public class DatastreamClientAdapter
  {
    private readonly DatastreamClient _client;
    private readonly ILogger _logger;
    private readonly bool _replicatorMode;
    private readonly IReplicatorHealthService? _replicatorHealthService;

    private readonly ConnectionStateTracker _connectionTracker = new ConnectionStateTracker();

    /// <summary>
    /// The replicator health check URL in use, or null when not in replicator mode
    /// </summary>
    internal string? ReplicatorHealthUrl { get; }

    /// <summary>
    /// Whether a replicator health service was created
    /// </summary>
    internal bool HasReplicatorHealthService => _replicatorHealthService != null;


    /// <summary>
    /// Creates a new datastream client adapter. In replicator mode a null or blank
    /// replicatorHealthUrl falls back to <see cref="ClientOptions.DefaultReplicatorHealthUrl"/>;
    /// outside replicator mode it is ignored.
    /// </summary>
    public DatastreamClientAdapter(string baseUrl, ILogger logger, string apiKey, ICacheProvider provider, DatastreamOptions options, bool replicatorMode = false, string? replicatorHealthUrl = null)
    {
      _logger = logger;
      _replicatorMode = replicatorMode;

      // Resolved up front, defaulting to ClientOptions.DefaultReplicatorHealthUrl
      // like the other SDKs
      ReplicatorHealthUrl = ClientOptions.ResolveReplicatorHealthUrl(_replicatorMode, replicatorHealthUrl);

      // Built before the health poller starts: a caller whose construction
      // fails has no adapter to close, so nothing may be left running when
      // this constructor throws.
      _client = new DatastreamClient(
          baseUrl,
          logger,
          apiKey,
          _connectionTracker.UpdateConnectionState, // callback to update connection state
          provider,
          options.CacheTTL,
          null, // default websocket client
          options,
          _replicatorMode ? GetReplicatorCacheVersionWithFallback : null, // cache version provider
          _replicatorMode
          );

      // Initialize replicator health service if in replicator mode
      if (ReplicatorHealthUrl != null)
      {
        try
        {
          // Create a simple HTTP client for health checks
          var httpClient = new System.Net.Http.HttpClient();
          _replicatorHealthService = new ReplicatorHealthService(httpClient, ReplicatorHealthUrl, logger);

          // Subscribe to cache version changes for logging and potential cache invalidation
          _replicatorHealthService.CacheVersionChanged += OnCacheVersionChanged;

          _replicatorHealthService.Start();
        }
        catch
        {
          _replicatorHealthService?.Dispose();
          _client.Dispose();
          throw;
        }
      }
    }

    /// <summary>
    /// Updates company metrics based on an event tracking request.
    /// This method forwards the request to the datastream client to update the metric value
    /// for the matching event type.
    /// </summary>
    /// <param name="eventBody">The event tracking request containing company keys and event details</param>
    /// <returns>Boolean indicating if the metrics were successfully updated</returns>
    public bool UpdateCompanyMetrics(EventBodyTrack eventBody)
    {
      return _client.UpdateCompanyMetrics(eventBody);
    }

    /// <summary>
    /// Start the datastream client
    /// </summary>
    public void Start()
    {
      _client.Start();
    }

    /// <summary>
    /// Close the datastream client
    /// </summary>
    public void Close()
    {
      if (_replicatorHealthService != null)
      {
        _replicatorHealthService.CacheVersionChanged -= OnCacheVersionChanged;
        _replicatorHealthService.Dispose();
      }
      _client.Dispose();
    }

    /// <summary>
    /// Check if replicator is ready (only valid in replicator mode).
    /// In replicator mode this reports the replicator's readiness, which is the same value
    /// as <see cref="IsCacheReady"/>; prefer that method when deciding whether flag checks
    /// are served from the cache.
    /// </summary>
    public bool IsReplicatorReady()
    {
      return _replicatorMode && _replicatorHealthService?.IsHealthy == true;
    }

    /// <summary>
    /// Whether flag checks may be evaluated from the cache. In replicator mode this is the
    /// <c>ready</c> field from the last health poll that got an answer; a poll that gets none
    /// keeps the previous value, and before the first answer it is false. While it is false,
    /// flag checks skip the cache and use the API. Outside replicator mode it
    /// is always true, because the SDK fills its own cache over the websocket and fetches misses
    /// on demand.
    /// </summary>
    public bool IsCacheReady()
    {
      return !_replicatorMode || IsReplicatorReady();
    }

    /// <summary>
    /// Check if running in replicator mode
    /// </summary>
    public bool IsReplicatorMode()
    {
      return _replicatorMode;
    }

    internal bool IsRulesEngineAvailable() => _client.RulesEngineAvailable;

    /// <summary>
    /// Whether the current connection has received its full flags snapshot,
    /// waiting up to <paramref name="timeout"/> for it when given. Until then
    /// flag checks that miss the cache fall back to the API.
    /// </summary>
    public async Task<bool> IsReadyAsync(TimeSpan? timeout = null)
    {
      if (timeout.HasValue)
      {
        return await _client.WaitForFlagsSnapshotAsync(timeout.Value);
      }
      return _client.FlagsSnapshotReceived;
    }

    /// <summary>
    /// Gets the cache version from the replicator, attempting an immediate check if not available
    /// </summary>
    private string? GetReplicatorCacheVersionWithFallback()
    {
      if (_replicatorHealthService == null)
        return null;

      // If we already have a cache version, return it immediately
      if (!string.IsNullOrEmpty(_replicatorHealthService.CacheVersion))
        return _replicatorHealthService.CacheVersion;

      // If we don't have a cache version yet, try to get it synchronously
      // This handles the case where flag checks happen before the first health check
      try
      {
        var task = _replicatorHealthService.GetCacheVersionAsync();
        if (task.Wait(TimeSpan.FromSeconds(2))) // Wait up to 2 seconds
        {
          return task.Result;
        }
        else
        {
          _logger.LogDebug("Timed out waiting for replicator cache version");
          return null;
        }
      }
      catch (Exception ex)
      {
        _logger.LogDebug(ex, "Failed to get replicator cache version");
        return null;
      }
    }

    /// <summary>
    /// Handle cache version changes from the replicator
    /// </summary>
    private void OnCacheVersionChanged(string? oldVersion, string? newVersion)
    {
      _logger.LogInformation("Cache version changed from {OldVersion} to {NewVersion} - new cache keys will use updated version",
          oldVersion ?? "(null)", newVersion ?? "(null)");
      
      // Note: Cache invalidation is automatic because cache keys include the version.
      // Old cache entries will naturally become inaccessible as new operations use the new version.
    }

    /// <summary>
    /// Get the cache version from replicator (only valid in replicator mode)
    /// </summary>
    public string? GetReplicatorCacheVersion()
    {
      return _replicatorMode ? _replicatorHealthService?.CacheVersion : null;
    }

    /// <summary>
    /// Get a task that completes when the datastream connection is established.
    /// This reports the websocket connection state. In replicator mode the SDK does not open a
    /// websocket, so this does not reflect replicator readiness; use <see cref="IsCacheReady"/>.
    /// </summary>
    /// <param name="timeout">Optional timeout for the connection check</param>
    /// <returns>A task that completes with true if connected, or false if timeout or not connected</returns>
    public async Task<bool> IsConnectedAsync(TimeSpan? timeout = null)
    {
      if (timeout.HasValue)
      {
        try
        {
          bool isConnected = await _connectionTracker.WaitForConnectionAsync(timeout.Value);
          return isConnected;
        }
        catch (OperationCanceledException)
        {
          // Timeout occurred
          return false;
        }
        catch (Exception ex)
        {
          _logger.LogError(ex, "Error checking datastream connection");
          return false;
        }
      }

      // No timeout - just return current state
      return _connectionTracker.IsConnected;
    }

    /// <summary>
    /// Check a feature flag via datastream.
    /// In replicator mode this throws, without reading the cache, while <see cref="IsCacheReady"/>
    /// is false, and throws when the flag is not in the cache; callers fall back to the API.
    /// </summary>
    ///
    /// <remarks>Kept as its own method rather than folded into the preflight
    /// overload with a default argument, so callers compiled against this
    /// signature keep binding to it.</remarks>
    public Task<CheckFlagResult> CheckFlag(CheckFlagRequestBody request, string flagKey)
    {
      return CheckFlag(request, flagKey, null);
    }

    /// <summary>
    /// Check a feature flag via datastream, gating on hypothetical usage.
    ///
    /// <para>A preflight is usage the caller is about to record. Every local
    /// evaluation below gates on it, so a credit-aware check that falls back to
    /// a plain one still answers for the post-call balance.</para>
    /// </summary>
    public async Task<CheckFlagResult> CheckFlag(CheckFlagRequestBody request, string flagKey, PreflightRequestBody? preflight)
    {
      CancellationToken cancellationToken = CancellationToken.None;

      if (!IsCacheReady())
      {
        _logger.LogDebug("Replicator mode: cache not ready, skipping cache for flag '{FlagKey}'", flagKey);
        throw new InvalidOperationException($"Replicator cache is not ready - API fallback required for flag '{flagKey}'");
      }
      
      var needsCompany = request.Company != null && request.Company.Count > 0;
      var needsUser = request.User != null && request.User.Count > 0;

      // Always try to get cached resources first
      var cachedFlag = await _client.GetFlag(flagKey);
      RulesengineCompany? cachedCompany = null;
      RulesengineUser? cachedUser = null;

      if (needsCompany && request.Company != null)
      {
        cachedCompany = await _client.GetCompanyFromCache(request.Company);
      }
      if (needsUser && request.User != null)
      {
        cachedUser = await _client.GetUserFromCache(request.User);
      }

      // Check if all required resources are available in cache
      bool flagInCache = cachedFlag != null;
      bool allRequiredResourcesInCache = flagInCache && 
                                       (!needsCompany || cachedCompany != null) && 
                                       (!needsUser || cachedUser != null);

      if (_replicatorMode)
      {
        // The cache is ready (checked above), so evaluate from it as the Go client does.
        if (!flagInCache)
        {
          _logger.LogDebug("Replicator mode: Flag '{FlagKey}' missing from cache, falling back to API", flagKey);
          throw new InvalidOperationException($"Flag '{flagKey}' not found in replicator cache - API fallback required");
        }

        if (!allRequiredResourcesInCache)
        {
          // The replicator owns populating the cache, so evaluate with what it holds rather than fetching
          _logger.LogWarning("Replicator mode: Some required resources missing from cache for flag '{FlagKey}', evaluating with available data", flagKey);
        }

        var replicatedParent = await ResolveParent(cachedCompany, cancellationToken);
        return await _client.CheckFlag(cachedCompany, cachedUser, cachedFlag!, preflight, replicatedParent);
      }
      else
      {
        // Not in replicator mode - standard datastream behavior
        if (allRequiredResourcesInCache)
        {
          // All required resources in cache - evaluate flag
          var parent = await ResolveParent(cachedCompany, cancellationToken);
          return await _client.CheckFlag(cachedCompany, cachedUser, cachedFlag!, preflight, parent);
        }

        // Before this connection's snapshot lands, a missing flag may simply
        // not have arrived, so only the API can answer for it.
        if (cachedFlag == null && !_client.FlagsSnapshotReceived)
        {
          throw new InvalidOperationException($"Flags not yet loaded from datastream, cannot evaluate flag '{flagKey}' locally");
        }

        if (cachedFlag == null)
        {
          return new CheckFlagResult
          {
            Reason = "FlagNotFound",
            FlagKey = flagKey,
            Value = false,
            Error = Errors.ErrorFlagNotFound,
          };
        }

        // Missing company/user resources - check if we're connected to datastream for fetching
        if (!_connectionTracker.IsConnected)
        {
          throw new InvalidOperationException("Not connected to datastream and missing required resources");
        }

        // Fetch missing company/user data from datastream
        try
        {
          RulesengineCompany? company = cachedCompany;
          RulesengineUser? user = cachedUser;

          if (needsCompany && company == null && request.Company != null)
          {
            company = await _client.GetCompanyAsync(request.Company, cancellationToken);
          }

          if (needsUser && user == null && request.User != null)
          {
            user = await _client.GetUserAsync(request.User, cancellationToken);
          }

          var parent = await ResolveParent(company, cancellationToken);
          return await _client.CheckFlag(company, user, cachedFlag, preflight, parent);
        }
        catch (Exception ex)
        {
          // A slow or failed fetch says nothing about the flag, so the caller
          // falls back to the API instead of reading it as false.
          _logger.LogWarning(ex, "Error fetching missing resources for flag {FlagKey}, falling back to API", flagKey);
          throw;
        }
      }
    }

    /// <summary>
    /// The cached flag definition, or null when the flag has not streamed in.
    /// </summary>
    internal ValueTask<RulesengineFlag?> GetCachedFlag(string flagKey) => _client.GetFlag(flagKey);

    /// <summary>
    /// The cached company, without asking the stream for one that is missing. A child
    /// comes back with its parent's credits pooled in only when the parent is cached
    /// too and the engine can pool; otherwise with its own figures.
    /// </summary>
    internal async ValueTask<RulesengineCompany?> GetCachedCompany(Dictionary<string, string> keys)
    {
      var company = await _client.GetCompanyFromCache(keys);
      var parentId = company?.GetParentId();
      if (company == null || parentId == null || !_client.CanPoolParent)
      {
        return company;
      }

      var parent = await _client.GetCompanyFromCache(DatastreamClient.CompanyIdKeys(parentId));
      return parent == null ? company : _client.MergeParent(company, parent);
    }

    /// <summary>
    /// The cached company with its own credit figures, never pooled with its parent.
    /// </summary>
    internal ValueTask<RulesengineCompany?> GetCachedCompanyWithoutParent(Dictionary<string, string> keys) =>
     _client.GetCompanyFromCache(keys);

    /// <summary>
    /// Resolves a company the way a plain datastream flag check does:
    /// cache-first, then a live fetch over the websocket that waits for the
    /// entity to stream back. A child comes back with its parent's credits
    /// pooled in, and this throws when the parent cannot be had. Returns null
    /// when the company cannot be resolved, which the lease paths treat as a
    /// reason to fall back rather than to deny.
    /// </summary>
    internal async Task<RulesengineCompany?> ResolveCompany(Dictionary<string, string> keys, CancellationToken cancellationToken = default)
    {
      var company = await ResolveCompanyWithoutParent(keys, cancellationToken);
      var parent = await ResolveParent(company, cancellationToken);
      if (company == null || parent == null)
      {
        return company;
      }
      if (!_client.CanPoolParent)
      {
        throw new InvalidOperationException($"WASM rules engine cannot pool parent company '{parent.Id}'");
      }
      return _client.MergeParent(company, parent);
    }

    /// <summary>
    /// Resolves a company the way <see cref="ResolveCompany"/> does but with its
    /// own credit figures, so it never waits on or fails with the company's parent.
    /// </summary>
    internal async Task<RulesengineCompany?> ResolveCompanyWithoutParent(Dictionary<string, string> keys, CancellationToken cancellationToken = default)
    {
      var cached = await _client.GetCompanyFromCache(keys);
      if (cached != null || !_connectionTracker.IsConnected)
      {
        return cached;
      }
      return await _client.GetCompanyAsync(keys, cancellationToken);
    }

    /// <summary>
    /// The parent a child company names, cache first, then over the websocket.
    /// Null for a company with no parent. The replicator fills the cache, so in
    /// replicator mode an uncached parent is null and the child evaluates with its
    /// own figures. Otherwise a parent that cannot be had throws, so the caller
    /// falls back to the API, which serves the pooled view.
    /// </summary>
    private async Task<RulesengineCompany?> ResolveParent(RulesengineCompany? company, CancellationToken cancellationToken)
    {
      var parentId = company?.GetParentId();
      if (parentId == null)
      {
        return null;
      }

      var keys = DatastreamClient.CompanyIdKeys(parentId);
      var parent = await _client.GetCompanyFromCache(keys);
      if (parent == null)
      {
        if (_replicatorMode)
        {
          _logger.LogDebug("Parent company '{ParentId}' is not cached; evaluating company '{CompanyId}' with its own credits", parentId, company!.Id);
          return null;
        }
        if (!_connectionTracker.IsConnected)
        {
          throw new InvalidOperationException($"Parent company '{parentId}' is not cached and datastream is not connected");
        }
        try
        {
          parent = await _client.GetCompanyAsync(keys, cancellationToken);
        }
        catch (Exception ex)
        {
          throw new InvalidOperationException($"Failed to get parent company '{parentId}'", ex);
        }
      }

      if (parent == null || parent.Id != parentId)
      {
        throw new InvalidOperationException($"Parent company '{parentId}' not found");
      }
      return parent;
    }

    /// <summary>
    /// Resolves a user the same way <see cref="ResolveCompany"/> resolves a
    /// company. Evaluating with a missing user is not an option: it would
    /// silently skip user-targeted rules and overrides.
    /// </summary>
    internal async Task<RulesengineUser?> ResolveUser(Dictionary<string, string> keys, CancellationToken cancellationToken = default)
    {
      var cached = await _client.GetUserFromCache(keys);
      if (cached != null || !_connectionTracker.IsConnected)
      {
        return cached;
      }
      return await _client.GetUserAsync(keys, cancellationToken);
    }

    /// <summary>
    /// Runs the local rules engine against an already-resolved company, user
    /// and flag, threading the caller's hypothetical usage through.
    /// </summary>
    internal Task<CheckFlagResult> Evaluate(RulesengineCompany? company, RulesengineUser? user, RulesengineFlag flag, PreflightRequestBody? preflight = null) =>
     _client.CheckFlag(company, user, flag, preflight);

    private class ConnectionStateTracker
    {
      private bool _isConnected = false;
      private readonly SemaphoreSlim _stateLock = new SemaphoreSlim(1, 1);
      private TaskCompletionSource<bool>? _waitTask = null;

      /// <summary>
      /// Gets the current connection state
      /// </summary>
      public bool IsConnected => _isConnected;

      /// <summary>
      /// Update the connection state
      /// </summary>
      public void UpdateConnectionState(bool connected)
      {
        _stateLock.Wait();
        try
        {
          if (_isConnected != connected)
          {
            _isConnected = connected;

            // If we have a waiting task and we're now connected, complete it
            if (connected && _waitTask != null && !_waitTask.Task.IsCompleted)
            {
              _waitTask.TrySetResult(true);
            }
          }
        }
        finally
        {
          _stateLock.Release();
        }
      }

      /// <summary>
      /// Wait for the connection to be established or timeout
      /// </summary>
      public async Task<bool> WaitForConnectionAsync(TimeSpan timeout)
      {
        // Fast path - already connected
        if (_isConnected)
        {
          return true;
        }

        // Create a task to wait for connection
        TaskCompletionSource<bool> waitTask = new TaskCompletionSource<bool>();

        await _stateLock.WaitAsync();
        try
        {
          // Check again under lock - might have connected
          if (_isConnected)
          {
            return true;
          }

          // Set the wait task
          _waitTask = waitTask;
        }
        finally
        {
          _stateLock.Release();
        }

        // Wait with timeout
        using var cts = new CancellationTokenSource(timeout);
        var completionTask = await Task.WhenAny(
            waitTask.Task,
            Task.Delay(Timeout.Infinite, cts.Token)
        );

        // If we get here with cancellation, it was a timeout
        if (cts.IsCancellationRequested)
        {
          await _stateLock.WaitAsync();
          try
          {
            if (_waitTask == waitTask)
            {
              _waitTask = null;
            }
          }
          finally
          {
            _stateLock.Release();
          }
          return false;
        }

        return true;
      }
    }

  }
}
