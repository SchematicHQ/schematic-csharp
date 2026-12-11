using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using OneOf.Types;
using SchematicHQ.Client.RulesEngine;
using SchematicHQ.Client.RulesEngine.Utils;
using SchematicHQ.Client;
using SchematicHQ.Client.Cache;
using System.Threading.Tasks;


namespace SchematicHQ.Client.Datastream
{
  public class DatastreamClient : IDisposable
  {
    private readonly ILogger _logger;
    private readonly string _apiKey;
    private readonly Uri _baseUrl;
    private readonly TimeSpan _cacheTtl;
    private readonly Action<bool> _connectionStateCallback;
    private IWebSocketClient _webSocket;

    // Local flag evaluator (shared Rust rules engine, hosted via WASM). Null when
    // initialization failed, in which case flag checks fall back to the API.
    private readonly WasmRulesEngine? _rulesEngine;

    private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
    private readonly SemaphoreSlim _reconnectSemaphore = new SemaphoreSlim(1, 1);
    private CancellationTokenSource _readCancellationSource = new CancellationTokenSource();

    // Cache providers
    private readonly ICacheProvider _cacheProvider;
    private readonly ICacheProvider _flagsCache;

    // Set when the provider can overwrite a value without touching its expiry
    private readonly IKeepTtlCacheProvider? _keepTtlCache;

    // In replicator mode the replicator owns cache key lifetimes
    private readonly bool _replicatorMode;
    
    // Cache version provider (optional, for replicator mode)
    private readonly Func<string?>? _cacheVersionProvider;

    // Pending request tracking
    private readonly Dictionary<string, List<TaskCompletionSource<RulesengineCompany?>>> _pendingCompanyRequests = new Dictionary<string, List<TaskCompletionSource<RulesengineCompany?>>>();
    private readonly Dictionary<string, List<TaskCompletionSource<RulesengineUser?>>> _pendingUserRequests = new Dictionary<string, List<TaskCompletionSource<RulesengineUser?>>>();
    private TaskCompletionSource<bool>? _pendingFlagRequest;
    private readonly object _pendingRequestsLock = new object();

    // Completes once a full flags snapshot lands on the current connection.
    // Until then a flag missing from cache may just not have arrived yet.
    private TaskCompletionSource<bool> _flagsSnapshot = NewFlagsSnapshotSource();
    private readonly object _flagsSnapshotLock = new object();

    // Company update locking - per-company locks to prevent concurrent modifications
    private readonly ConcurrentDictionary<string, SemaphoreSlim> _companyUpdateLocks = new ConcurrentDictionary<string, SemaphoreSlim>();
    private readonly object _companyLockCleanupLock = new object();
    private int _lockCleanupCounter = 0;
    private const int LOCK_CLEANUP_THRESHOLD = 100; // Clean up every 100 operations

    // Constants
    private const string DefaultBaseUrl = "wss://datastream.schematichq.com";
    private const int MaxReconnectAttempts = 5;
    private static readonly TimeSpan MinReconnectDelay = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan MaxReconnectDelay = TimeSpan.FromSeconds(60);
    private static readonly TimeSpan PongWait = TimeSpan.FromSeconds(30); // 30 seconds wait for Pong
    private static readonly TimeSpan PingPeriod = PongWait * .9; // 90% of PongWait
    private static readonly TimeSpan ResourceTimeout = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan MaxCacheTTL = TimeSpan.FromDays(30); // Maximum TTL for cache items

    // Cache key prefixes
    private const string CacheKeyPrefixCompany = "company";
    private const string CacheKeyPrefixFlags = "flags";
    private const string CacheKeyPrefixUser = "user";

    // The server resolves company keys of exactly {"id": "comp_..."} by company id,
    // without an entity-key lookup.
    private const string CompanyIdKey = "id";
    private const string CompanyIdPrefix = "comp_";

    // Authentication error close code
    private const int AuthErrorCloseCode = 4001;

    // Reason returned, with the flag's default value, when the WASM rules engine
    // throws while evaluating a flag.
    internal const string ReasonRulesEngineError = "RULES_ENGINE_ERROR";

    // Handshake headers attached to the WebSocket connection so the backend can
    // distinguish direct-SDK connections from the schematic-datastream-replicator
    // and correlate either to a specific release. Mode is always "direct" here —
    // replicator mode in this SDK doesn't open a WebSocket at all.
    private const string ClientName = "schematic-csharp";
    private const string DatastreamModeDirect = "direct";
    private const string UnknownVersion = "unknown";

    private static readonly Random _jitterRandom = new Random();
    private static readonly object _randomLock = new object();

    public DatastreamClient(
        string baseUrl,
        ILogger logger,
        string apiKey,
        Action<bool> connectionStateCallback,
        ICacheProvider cacheProvider,
        TimeSpan? cacheTtl = null,
        IWebSocketClient? webSocket = null,
        DatastreamOptions? options = null,
        Func<string?>? cacheVersionProvider = null,
        bool replicatorMode = false
    )
    {
      _replicatorMode = replicatorMode;
      _logger = logger ?? throw new ArgumentNullException(nameof(logger));
      _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
      _connectionStateCallback = connectionStateCallback ?? throw new ArgumentNullException(nameof(connectionStateCallback));
      _cacheVersionProvider = cacheVersionProvider;

      // Use options if provided, otherwise use default values
      options ??= new DatastreamOptions();
      _cacheTtl = cacheTtl ?? options.CacheTTL ?? TimeSpan.FromHours(24);

      if (string.IsNullOrEmpty(baseUrl))
      {
        baseUrl = DefaultBaseUrl;
      }

      _baseUrl = GetBaseUrl(baseUrl);

      // Initialize cache providers
      // Use the greater value between the configured TTL and the default maximum TTL
      var flagTTL = MaxCacheTTL;
      if (_cacheTtl > MaxCacheTTL)
      {
        flagTTL = _cacheTtl;
      }
      
      _cacheProvider = new DatastreamCacheDecorator(cacheProvider, _cacheTtl);
      _flagsCache = new DatastreamCacheDecorator(cacheProvider, flagTTL);
      _keepTtlCache = cacheProvider as IKeepTtlCacheProvider;
      
      _webSocket = webSocket ?? new StandardWebSocketClient();

      // Initialize the WASM rules engine. On failure, degrade gracefully: flag
      // checks fall back to the API rather than throwing.
      try
      {
        var rulesEngine = new WasmRulesEngine(_logger);
        rulesEngine.Initialize();
        _rulesEngine = rulesEngine;
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Failed to initialize WASM rules engine; flag checks will fall back to the API");
        _rulesEngine = null;
      }
    }

    public void Start()
    {
      Task.Run(ConnectAndReadAsync);
    }

    private Uri GetBaseUrl(string baseUrl)
    {
      var uri = new Uri(baseUrl);

      string newHost;

      // Handle special cases
      if (uri.Host == "localhost" || uri.HostNameType == UriHostNameType.IPv4 || uri.HostNameType == UriHostNameType.IPv6)
      {
        // For localhost or IP addresses, use as-is and don't add subdomain
        newHost = uri.Host;
      }
      else
      {
        // Extract the domain parts
        string[] hostParts = uri.Host.Split('.');
        string rootDomain;

        // Handle different domain formats
        if (hostParts.Length >= 2)
        {
          // Take the last two parts (example.com)
          rootDomain = string.Join(".", hostParts.Skip(Math.Max(0, hostParts.Length - 2)).Take(2));
        }
        else
        {
          rootDomain = uri.Host;
        }

        // Create new host with datastream subdomain
        newHost = $"datastream.{rootDomain}";
      }

      var builder = new UriBuilder(uri)
      {
        Host = newHost,
        Scheme = uri.Scheme == "https" ? "wss" : "ws",
        Path = "/datastream"
      };

      return builder.Uri;
    }

    private async Task ConnectAndReadAsync()
    {
      var attempts = 0;

      while (!_cancellationTokenSource.Token.IsCancellationRequested)
      {
        try
        {
          await _reconnectSemaphore.WaitAsync();
          if (_readCancellationSource.IsCancellationRequested)
          {
            _readCancellationSource.Dispose();
            _readCancellationSource = new CancellationTokenSource();
          }
          ResetFlagsSnapshot();
          _webSocket.Options.SetRequestHeader("X-Schematic-Api-Key", _apiKey);
          _webSocket.Options.SetRequestHeader("X-Schematic-Datastream-Mode", DatastreamModeDirect);
          _webSocket.Options.SetRequestHeader("X-Schematic-Client", ClientName);
          _webSocket.Options.SetRequestHeader("X-Schematic-Client-Version", string.IsNullOrEmpty(SchematicHQ.Client.Version.Current) ? UnknownVersion : SchematicHQ.Client.Version.Current);
          _webSocket.Options.KeepAliveInterval = PingPeriod; // Set keep-alive interval

          try
          {

            await _webSocket.ConnectAsync(_baseUrl, _cancellationTokenSource.Token);
            _logger.LogInformation("Connected to Schematic WebSocket");
            attempts = 0;

            // Signal connection state
            _connectionStateCallback(true);

            // Start reading messages
            var readTask = ReadMessagesAsync();

            // Request all flags, but race against readTask so that if the
            // connection closes (e.g. auth error) we surface it immediately
            // instead of waiting for the flags timeout.
            var flagsTask = GetAllFlagsAsync(_cancellationTokenSource.Token);
            var completed = await Task.WhenAny(flagsTask, readTask);

            if (completed == readTask)
            {
              // readTask finished first — either the connection dropped or
              // an exception was thrown (e.g. WebSocketAuthenticationException).
              // Await it to propagate any exception.
              await readTask;

              // If readTask completed without error the connection simply closed;
              // fall through to trigger reconnection.
            }
            else
            {
              // flagsTask finished first — propagate any flags error
              await flagsTask;

              // Flags loaded successfully; now wait for the read loop
              // to finish (disconnection or error).
              await readTask;
            }

            _readCancellationSource.Token.ThrowIfCancellationRequested();
          }
          catch (Exception connectEx)
          {
            // Handle connection errors specifically
            _logger.LogError(connectEx, "Failed to connect to WebSocket");
            // Don't rethrow - allow the outer exception handler to handle retries
            throw;
          }
          finally
          {
            // The next connection's snapshot may delete or add flags, so the
            // cache stops counting as complete until it arrives.
            ResetFlagsSnapshot();

            // Ensure connection is closed before reconnecting
            if (_webSocket.State == WebSocketState.Open)
            {
              try
              {
                await _webSocket.CloseAsync(
                    WebSocketCloseStatus.NormalClosure,
                    "Reconnecting",
                    CancellationToken.None
                );
              }
              catch (Exception ex)
              {
                _logger.LogError(ex, "Error closing WebSocket");
                _webSocket.Abort();
              }
            }
          }
        }
        catch (WebSocketAuthenticationException authEx)
        {
          _reconnectSemaphore.Release();
          _logger.LogError(authEx, "WebSocket authentication failed (close code {CloseCode})", authEx.CloseCode);
          _connectionStateCallback(false);
          return;
        }
        catch (Exception connectionEx)
        {
          _reconnectSemaphore.Release();
          _logger.LogError(connectionEx, "WebSocket connection error");
          attempts++;
          _connectionStateCallback(false);

          if (_webSocket != null)
          {
            try { _webSocket.Dispose(); } catch { /* ignore */ }
          }
          _webSocket = new StandardWebSocketClient();

          if (attempts >= MaxReconnectAttempts)
          {
            _logger.LogError("Unable to connect to server after {MaxReconnectAttempts} attempts", MaxReconnectAttempts);
            return;
          }

          await Task.Delay(CalculateBackoffDelay(attempts));
        }
      }
    }

    private TimeSpan CalculateBackoffDelay(int attempt)
    {
      int jitterMs;
      // Add jitter to prevent synchronized reconnection attempts
      // Thread-safe access to the shared Random instance
      lock (_randomLock)
      {
        jitterMs = _jitterRandom.Next((int)MinReconnectDelay.TotalMilliseconds);
      }

      var jitter = TimeSpan.FromMilliseconds(jitterMs);

      // Exponential backoff with a cap
      var delay = TimeSpan.FromMilliseconds(Math.Pow(2, attempt - 1) * MinReconnectDelay.TotalMilliseconds) + jitter;
      if (delay > MaxReconnectDelay)
      {
        delay = MaxReconnectDelay + jitter; // Ensure jitter is added even when capped
      }

      return delay;
    }

    private async Task ReadMessagesAsync()
    {
      var buffer = new byte[4096];
      var receiveBuffer = new List<byte>();
      _logger.LogInformation("Starting to read messages from WebSocket");
      try
      {
        while (_webSocket.State == WebSocketState.Open && !_cancellationTokenSource.Token.IsCancellationRequested)
        {
          WebSocketReceiveResult result;
          try
          {
            do
            {
              result = await _webSocket.ReceiveAsync(
                  new ArraySegment<byte>(buffer),
                  _cancellationTokenSource.Token);

              if (result.MessageType == WebSocketMessageType.Close)
              {
                // Check for authentication error (close code 4001)
                if (result.CloseStatus.HasValue && (int)result.CloseStatus.Value == AuthErrorCloseCode)
                {
                  throw new WebSocketAuthenticationException(
                      (int)result.CloseStatus.Value,
                      result.CloseStatusDescription);
                }
                return;
              }

              receiveBuffer.AddRange(new ArraySegment<byte>(buffer, 0, result.Count));
            }
            while (!result.EndOfMessage);

            if (result.MessageType == WebSocketMessageType.Text)
            {
              var buffArray = receiveBuffer.ToArray();
              var message = Encoding.UTF8.GetString(buffArray);
              receiveBuffer.Clear();

              if (string.IsNullOrEmpty(message))
              {
                _logger.LogDebug("Received empty message from WebSocket");
                return; // Trigger reconnection
              }

              try
              {
                var response = JsonSerializer.Deserialize<DataStreamResponse>(message);
                await HandleMessageResponse(response);
              }
              catch (Exception ex)
              {
                _logger.LogError(ex, "Failed to process WebSocket message");
              }
            }
          }
          catch (OperationCanceledException)
          {
            _logger.LogInformation("WebSocket read operation was cancelled");
            return;
          }
          catch (WebSocketAuthenticationException)
          {
            throw; // Let auth errors propagate
          }
          catch (Exception ex)
          {
            _logger.LogError(ex, "Error reading from WebSocket");
            return; // Exit and trigger reconnection
          }
        }
      }
      catch (WebSocketAuthenticationException)
      {
        throw; // Let auth errors propagate
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Fatal error in ReadMessagesAsync");
      }
      finally
      {
        // Signal that reconnection should happen
        if (!_cancellationTokenSource.IsCancellationRequested)
        {
          _logger.LogInformation("Signaling for WebSocket reconnection");
          _readCancellationSource.Cancel();
        }
      }
    }

    private async Task HandleMessageResponse(DataStreamResponse? message)
    {
      if (message == null)
      {
        return;
      }

      if (message.MessageType == MessageType.Error)
      {
        HandleErrorMessage(message);
        return;
      }

      switch (message.EntityType)
      {
        case EntityType.Company:
          await HandleCompanyMessage(message);
          break;
        case EntityType.Flags:
          await HandleFlagsMessage(message);
          break;
        case EntityType.Flag:
          await HandleFlagMessage(message);
          break;
        case EntityType.User:
          await HandleUserMessage(message);
          break;
        default:
          _logger.LogError("Received unknown entity type: {EntityType}", message.EntityType);
          break;
      }
    }

    private async Task HandleFlagsMessage(DataStreamResponse response)
    {
      try
      {
        if (response.Data == null)
        {
          _logger.LogWarning("Received empty flags data");
          return;
        }

        var options = new JsonSerializerOptions
        {
          PropertyNameCaseInsensitive = true,
          // This REPLACES the existing converter with one that has the right settings
          Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower, false) }
        };

        var jsonString = response.Data.ToString() ?? string.Empty;
        var flags = JsonSerializer.Deserialize<List<RulesengineFlag>>(jsonString, options);
        var cacheKeys = new List<string>();

        if (flags == null || flags.Count == 0)
        {
          _logger.LogWarning("Received empty or null flags list");
          return;
        }

        foreach (var flag in flags)
        {
          if (string.IsNullOrEmpty(flag.Key))
          {
            _logger.LogDebug("Flag key is null, skipping flag: {FlagId}", flag.Id);
            continue;
          }
          var cacheKey = FlagCacheKey(flag.Key);
          await _flagsCache.Set(cacheKey, flag);
          cacheKeys.Add(cacheKey);
        }

        await _flagsCache.DeleteMissing(cacheKeys, $"{CacheKeyPrefixFlags}:*");

        lock (_flagsSnapshotLock)
        {
          _flagsSnapshot.TrySetResult(true);
        }

        lock (_pendingRequestsLock)
        {
          if (_pendingFlagRequest != null)
          {
            _pendingFlagRequest.TrySetResult(true);
          }
        }
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Failed to handle flags message");
      }
    }

    private async Task HandleFlagMessage(DataStreamResponse response)
    {
      try
      {
        if (response.Data == null)
        {
          _logger.LogWarning("Received empty flag data");
          return;
        }

        var options = new JsonSerializerOptions
        {
          PropertyNameCaseInsensitive = true,
          // This REPLACES the existing converter with one that has the right settings
          Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower, false) }
        };

        var jsonString = response.Data.ToString() ?? string.Empty;

        if (response.MessageType == MessageType.Delete)
        {
          // Handle single flag deletion
          var deleteData = JsonSerializer.Deserialize<dynamic>(jsonString, options);
          string? flagKey = null;

          // Try to extract the flag key from the delete message
          if (deleteData != null)
          {
            var deleteDict = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonString, options);
            if (deleteDict != null)
            {
              if (deleteDict.TryGetValue("key", out var keyValue))
              {
                flagKey = keyValue?.ToString();
              }
              else if (deleteDict.TryGetValue("id", out var idValue))
              {
                flagKey = idValue?.ToString();
              }
            }
          }

          if (!string.IsNullOrEmpty(flagKey))
          {
            var deleteCacheKey = FlagCacheKey(flagKey);
            await _flagsCache.Delete(deleteCacheKey);
            _logger.LogDebug("Deleted single flag from cache: {0}", flagKey);
          }
          else
          {
            _logger.LogWarning("Could not extract flag key from delete message");
          }

          return;
        }

        // Handle single flag creation/update
        var flag = JsonSerializer.Deserialize<RulesengineFlag>(jsonString, options);

        if (flag == null)
        {
          _logger.LogWarning("Received null flag data");
          return;
        }

        if (string.IsNullOrEmpty(flag.Key))
        {
          _logger.LogDebug("Flag key is null, skipping flag: {FlagId}", flag.Id);
          return;
        }

        var cacheKey = FlagCacheKey(flag.Key);
        await _flagsCache.Set(cacheKey, flag);
        _logger.LogDebug("Cached single flag: {0}", flag.Key);

        // Note: Unlike bulk flags processing, we do NOT call DeleteMissing for single flag updates
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Failed to handle single flag message");
      }
    }

    /// <summary>
    /// Helper method to notify pending requests with a success result
    /// </summary>
    private void NotifyPendingRequests<T>(T? entity, IDictionary<string, string> keys, string cacheKeyPrefix,
      Dictionary<string, List<TaskCompletionSource<T?>>> pendingRequests, string? companyId = null) where T : class
    {
      List<TaskCompletionSource<T?>> channelsToNotify = new List<TaskCompletionSource<T?>>();

      var cacheKeys = keys.Select(key => ResourceKeyToCacheKey<T>(cacheKeyPrefix, key.Key, key.Value)).ToList();
      // A company's keys never include its id, so a request made by id would
      // otherwise wait out its timeout.
      if (!string.IsNullOrEmpty(companyId))
      {
        cacheKeys.Add(ResourceKeyToCacheKey<T>(cacheKeyPrefix, CompanyIdKey, companyId!));
      }

      lock (_pendingRequestsLock)
      {
        foreach (var cacheKey in cacheKeys)
        {
          if (pendingRequests.TryGetValue(cacheKey, out var channels))
          {
            channelsToNotify.AddRange(channels);
            pendingRequests.Remove(cacheKey);
          }
        }
      }
      
      // Notify outside the lock
      foreach (var channel in channelsToNotify)
      {
        channel.TrySetResult(entity);
      }
    }
    
    private async Task HandleCompanyMessage(DataStreamResponse response)
    {
      try
      {
        if (response.Data == null)
        {
          _logger.LogWarning("Received empty company data");
          return;
        }

        var options = new JsonSerializerOptions
        {
          PropertyNameCaseInsensitive = true,
          TypeInfoResolver = CompanyParent.Resolver(),
          Converters = {
            new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower, false),
            new EntityTypeConverter()
          }
        };

        var jsonString = response.Data.ToString() ?? string.Empty;

        RulesengineCompany? company;

        if (response.MessageType == MessageType.Partial)
        {
          if (string.IsNullOrEmpty(response.EntityId))
          {
            _logger.LogError("Partial company message missing entity_id");
            return;
          }
          var id = response.EntityId;

          var existingIdKey = CompanyIdCacheKey(id);
          var existing = await _cacheProvider.Get<RulesengineCompany>(existingIdKey);
          if (existing == null)
          {
            _logger.LogWarning("Cache miss for partial company '{CompanyId}', skipping", id);
            return;
          }

          try
          {
            company = Merge.PartialCompany(existing, jsonString);
          }
          catch (Exception ex)
          {
            _logger.LogError(ex, "Failed to merge partial company");
            return;
          }
        }
        else
        {
          company = JsonSerializer.Deserialize<RulesengineCompany>(jsonString, options);
          if (company != null)
          {
            company.CreditPostpaid = Merge.CopyCreditPostpaid(company.CreditPostpaid);
          }
        }

        if (company == null)
        {
          _logger.LogWarning("Received null company data");
          return;
        }

        // Get the company-specific lock to coordinate with UpdateCompanyMetrics
        var companyLock = GetCompanyLock(company.Keys);
        var cached = false;

        try
        {
          // Wait for the lock with a reasonable timeout
          if (!await companyLock.WaitAsync(TimeSpan.FromSeconds(5)))
          {
            _logger.LogWarning("Timeout waiting for company lock during WebSocket update");
            return;
          }

          try
          {
            if (response.MessageType == MessageType.Delete)
            {
              // Handle deletion: remove ID key from data cache and resource keys from lookup cache
              var idKey = CompanyIdCacheKey(company.Id);
              await _cacheProvider.Delete(idKey);
              foreach (var key in company.Keys)
              {
                var resourceKey = ResourceKeyToCacheKey<RulesengineCompany>(CacheKeyPrefixCompany, key.Key, key.Value);
                await _cacheProvider.Delete(resourceKey);
              }

              return;
            }

            // Update cache using two-layer approach (inside the lock to prevent race conditions)
            await CacheCompanyForKeys(company);
            cached = true;

            // Notify pending requests
            NotifyPendingRequests(company, company.Keys, CacheKeyPrefixCompany, _pendingCompanyRequests, company.Id);
          }
          finally
          {
            // Always release the lock
            companyLock.Release();
          }
        }
        catch (Exception lockEx)
        {
          _logger.LogError(lockEx, "Error during locked company update");
        }

        if (cached)
        {
          SubscribeToParent(company);
        }
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Failed to handle company message");
      }
    }

    // This runs on the message reader, which is what delivers the parent, so the
    // fetch must not be awaited here. GetCompanyAsync's pending requests keep a
    // burst of siblings from requesting the same parent twice.
    private void SubscribeToParent(RulesengineCompany company)
    {
      var parentId = company.GetParentId();
      if (_replicatorMode || parentId == null)
      {
        return;
      }

      _ = Task.Run(async () =>
      {
        try
        {
          var keys = CompanyIdKeys(parentId);
          if (await GetCompanyFromCache(keys) != null)
          {
            return;
          }
          await GetCompanyAsync(keys, _cancellationTokenSource.Token);
        }
        catch (Exception ex)
        {
          _logger.LogDebug(ex, "Failed to subscribe to parent company '{ParentId}'", parentId);
        }
      });
    }

    private async Task HandleUserMessage(DataStreamResponse response)
    {
      try
      {
        if (response.Data == null)
        {
          _logger.LogWarning("Received empty user data");
          return;
        }

        var options = new JsonSerializerOptions
        {
          PropertyNameCaseInsensitive = true,
          Converters = {
            new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower, false),
            new EntityTypeConverter()
          }
        };
        var jsonString = response.Data.ToString() ?? string.Empty;

        RulesengineUser? user;

        if (response.MessageType == MessageType.Partial)
        {
          if (string.IsNullOrEmpty(response.EntityId))
          {
            _logger.LogError("Partial user message missing entity_id");
            return;
          }
          var id = response.EntityId;

          var existingIdKey = UserIdCacheKey(id);
          var existing = await _cacheProvider.Get<RulesengineUser>(existingIdKey);
          if (existing == null)
          {
            _logger.LogWarning("Cache miss for partial user '{UserId}', skipping", id);
            return;
          }

          try
          {
            user = Merge.PartialUser(existing, jsonString);
          }
          catch (Exception ex)
          {
            _logger.LogError(ex, "Failed to merge partial user");
            return;
          }
        }
        else
        {
          user = JsonSerializer.Deserialize<RulesengineUser>(jsonString, options);
        }

        if (user == null)
        {
          _logger.LogWarning("Received null user data");
          return;
        }

        if (response.MessageType == MessageType.Delete)
        {
          // Handle deletion: remove ID key from data cache and resource keys from lookup cache
          var idKey = UserIdCacheKey(user.Id);
          await _cacheProvider.Delete(idKey);
          foreach (var key in user.Keys)
          {
            var resourceKey = ResourceKeyToCacheKey<RulesengineUser>(CacheKeyPrefixUser, key.Key, key.Value);
            await _cacheProvider.Delete(resourceKey);
            _logger.LogDebug("Deleted user from cache with key: {0}", resourceKey);
          }
          return;
        }

        // Update cache using two-layer approach
        await CacheUserForKeys(user);

        // Notify pending requests
        NotifyPendingRequests(user, user.Keys, CacheKeyPrefixUser, _pendingUserRequests);
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Failed to handle user message");
      }
    }

    private void HandleErrorMessage(DataStreamResponse response)
    {
      try
      {
        if (response.Data == null)
        {
          _logger.LogWarning("Received empty error data");
          return;
        }

        // Deserialize the error message
        var jsonString = response.Data.ToString() ?? string.Empty;
        var error = JsonSerializer.Deserialize<DataStreamError>(jsonString);
        if (error != null)
        {
          if (!string.IsNullOrEmpty(error.Error))
          {
            _logger.LogError("Received error from server: {ServerError}", error.Error);
          }
          
          // Check if we have keys and entity type in the error response
          if (error.Keys != null && error.Keys.Count > 0 && error.EntityType.HasValue)
          {
            switch (error.EntityType.Value)
            {
              case EntityType.Company:
                NotifyPendingRequests<RulesengineCompany>(null, error.Keys, CacheKeyPrefixCompany, _pendingCompanyRequests);
                break;
              case EntityType.User:
                NotifyPendingRequests<RulesengineUser>(null, error.Keys, CacheKeyPrefixUser, _pendingUserRequests);
                break;
              default:
                _logger.LogWarning("Received error for unsupported entity type: {EntityType}", error.EntityType.Value);
                break;
            }
          }
        }
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Failed to deserialize error message");
      }
    }

    internal Task<CheckFlagResult> CheckFlag(RulesengineCompany? company, RulesengineUser? user, RulesengineFlag flag, CancellationToken cancellationToken = default)
    {
      return CheckFlag(company, user, flag, null, cancellationToken);
    }

    /// <summary>
    /// Evaluates a flag locally, threading the caller's hypothetical usage to
    /// the engine so the verdict accounts for the action about to happen.
    /// </summary>
    internal Task<CheckFlagResult> CheckFlag(RulesengineCompany? company, RulesengineUser? user, RulesengineFlag flag, PreflightRequestBody? preflight, CancellationToken cancellationToken = default)
    {
      return CheckFlag(company, user, flag, preflight, null, cancellationToken);
    }

    /// <summary>
    /// Evaluates a flag with a child company's parent pooled into it by the engine.
    /// Throws rather than evaluating the child alone when the engine cannot pool.
    /// </summary>
    internal Task<CheckFlagResult> CheckFlag(RulesengineCompany? company, RulesengineUser? user, RulesengineFlag flag, PreflightRequestBody? preflight, RulesengineCompany? parent, CancellationToken cancellationToken = default)
    {
      if (!RulesEngineAvailable)
      {
        return Task.FromException<CheckFlagResult>(new InvalidOperationException(
          $"WASM rules engine unavailable - API fallback required for flag '{flag.Key}'"));
      }
      if (parent != null && !_rulesEngine!.SupportsParent)
      {
        return Task.FromException<CheckFlagResult>(new InvalidOperationException(
          $"WASM rules engine cannot pool parent company '{parent.Id}' - API fallback required for flag '{flag.Key}'"));
      }

      try
      {
        var result = _rulesEngine!.CheckFlag(company, user, flag, preflight, parent);
        return Task.FromResult(result);
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error checking flag {FlagKey}", flag.Key);
        return Task.FromResult(new CheckFlagResult
        {
          Reason = ReasonRulesEngineError,
          FlagKey = flag.Key,
          FlagId = flag.Id,
          Error = ex,
          Value = flag.DefaultValue,
          CompanyId = company?.Id,
          UserId = user?.Id,
        });
      }
    }

    internal async Task<RulesengineCompany?> GetCompanyAsync(Dictionary<string, string> keys, CancellationToken cancellationToken)
    {

      var waitTask = new TaskCompletionSource<RulesengineCompany?>();
      var cacheKeys = new List<string>();
      bool shouldSendRequest = true;

      lock (_pendingRequestsLock)
      {
        foreach (var key in keys)
        {
          var cacheKey = ResourceKeyToCacheKey<RulesengineCompany>(CacheKeyPrefixCompany, key.Key, key.Value);
          cacheKeys.Add(cacheKey);

          if (_pendingCompanyRequests.TryGetValue(cacheKey, out var existingChannels))
          {
            existingChannels.Add(waitTask);
            shouldSendRequest = false; // Someone else already requested this
          }
          else
          {
            _pendingCompanyRequests[cacheKey] = new List<TaskCompletionSource<RulesengineCompany?>> { waitTask };
          }
        }
      }

      using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
      timeoutCts.CancelAfter(ResourceTimeout);

      try
      {
        // Inside the try so a failed send drops its pending entry; left behind,
        // it would stop every later request for these keys from being sent.
        if (shouldSendRequest)
        {
          var request = new DataStreamRequest
          {
            EntityType = EntityType.Company,
            Keys = keys
          };

          await SendWebSocketMessageAsync(request, cancellationToken);
        }

        var completedTask = await Task.WhenAny(
            waitTask.Task,
            Task.Delay(Timeout.Infinite, timeoutCts.Token)
        );

        if (completedTask == waitTask.Task)
        {
          return await waitTask.Task;
        }

        throw new TimeoutException("Timeout while waiting for company data");
      }
      catch (Exception)
      {
        // Clean up all channels involved in this request
        CleanupPendingCompanyRequests(cacheKeys, waitTask);
        throw;
      }
    }

    internal async Task<RulesengineUser?> GetUserAsync(Dictionary<string, string> keys, CancellationToken cancellationToken)
    {


      var waitTask = new TaskCompletionSource<RulesengineUser?>();
      var cacheKeys = new List<string>();
      bool shouldSendRequest = true;

      lock (_pendingRequestsLock)
      {
        foreach (var key in keys)
        {
          var cacheKey = ResourceKeyToCacheKey<RulesengineUser>(CacheKeyPrefixUser, key.Key, key.Value);
          cacheKeys.Add(cacheKey);

          if (_pendingUserRequests.TryGetValue(cacheKey, out var existingChannels))
          {
            existingChannels.Add(waitTask);
            shouldSendRequest = false; // Someone else already requested this
          }
          else
          {
            _pendingUserRequests[cacheKey] = new List<TaskCompletionSource<RulesengineUser?>> { waitTask };
          }
        }
      }

      if (shouldSendRequest)
      {
        var request = new DataStreamRequest
        {
          EntityType = EntityType.User,
          Keys = keys
        };

        await SendWebSocketMessageAsync(request, cancellationToken);
      }

      using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
      timeoutCts.CancelAfter(ResourceTimeout);

      try
      {
        var completedTask = await Task.WhenAny(
            waitTask.Task,
            Task.Delay(Timeout.Infinite, timeoutCts.Token)
        );

        if (completedTask == waitTask.Task)
        {
          return await waitTask.Task;
        }

        throw new TimeoutException("Timeout while waiting for user data");
      }
      catch (Exception)
      {
        // Clean up all channels involved in this request
        CleanupPendingUserRequests(cacheKeys, waitTask);
        throw;
      }
    }

    private async Task GetAllFlagsAsync(CancellationToken cancellationToken)
    {
      // Check if there is already a pending request for flags
      TaskCompletionSource<bool>? waitTask = null;

      lock (_pendingRequestsLock)
      {
        if (_pendingFlagRequest != null)
        {
          // If there is a pending request, use that
          return;
        }
        else if (_webSocket.State != WebSocketState.Open)
        {
          _logger.LogWarning("WebSocket is not open, cannot request flags data");
          return;
        }

        waitTask = new TaskCompletionSource<bool>();
        _pendingFlagRequest = waitTask;
      }

      try
      {
        var request = new DataStreamRequest
        {
          EntityType = EntityType.Flags
        };

        // Send the request for flags data
        await SendWebSocketMessageAsync(request, cancellationToken);

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(ResourceTimeout);

        var completedTask = await Task.WhenAny(
            waitTask.Task,
            Task.Delay(ResourceTimeout, timeoutCts.Token)
        );

        if (completedTask != waitTask.Task)
        {
          throw new TimeoutException("Timeout while waiting for flags data");
        }
      }
      finally
      {
        lock (_pendingRequestsLock)
        {
          _pendingFlagRequest = null;
        }
      }
    }

    internal bool FlagsSnapshotReceived => _flagsSnapshot.Task.IsCompleted;

    internal bool RulesEngineAvailable => _rulesEngine != null && _rulesEngine.IsInitialized;

    internal bool CanPoolParent => RulesEngineAvailable && _rulesEngine!.SupportsParent;

    /// <summary>
    /// A copy of the child with its parent's credits pooled in and parent_id cleared.
    /// </summary>
    internal RulesengineCompany MergeParent(RulesengineCompany company, RulesengineCompany parent)
    {
      if (!RulesEngineAvailable)
      {
        throw new InvalidOperationException("WASM rules engine unavailable");
      }
      return _rulesEngine!.MergeParent(company, parent);
    }

    internal async Task<bool> WaitForFlagsSnapshotAsync(TimeSpan timeout)
    {
      var snapshot = _flagsSnapshot.Task;
      if (snapshot.IsCompleted)
      {
        return true;
      }
      using var delayCts = new CancellationTokenSource();
      var completed = await Task.WhenAny(snapshot, Task.Delay(timeout, delayCts.Token));
      delayCts.Cancel();
      return completed == snapshot;
    }

    private static TaskCompletionSource<bool> NewFlagsSnapshotSource() =>
      new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

    private void ResetFlagsSnapshot()
    {
      lock (_flagsSnapshotLock)
      {
        if (_flagsSnapshot.Task.IsCompleted)
        {
          _flagsSnapshot = NewFlagsSnapshotSource();
        }
      }
    }

    internal async ValueTask<RulesengineFlag?> GetFlag(string key)
    {
      var flag = await _flagsCache.Get<RulesengineFlag>(FlagCacheKey(key));
      return flag;
    }

    internal async ValueTask<RulesengineCompany?> GetCompanyFromCache(Dictionary<string, string> keys)
    {
      var id = CompanyIdFromKeys(keys);
      if (id != null)
      {
        return await _cacheProvider.Get<RulesengineCompany>(CompanyIdCacheKey(id));
      }

      foreach (var key in keys)
      {
        var resourceKey = ResourceKeyToCacheKey<RulesengineCompany>(CacheKeyPrefixCompany, key.Key, key.Value);
        var companyId = await _cacheProvider.Get<string>(resourceKey);
        if (companyId != null)
        {
          var idKey = CompanyIdCacheKey(companyId);
          var company = await _cacheProvider.Get<RulesengineCompany>(idKey);
          if (company != null)
          {
            return company;
          }
        }
      }
      return null;
    }

    internal async ValueTask<RulesengineUser?> GetUserFromCache(Dictionary<string, string> keys)
    {
      foreach (var key in keys)
      {
        var resourceKey = ResourceKeyToCacheKey<RulesengineUser>(CacheKeyPrefixUser, key.Key, key.Value);
        var userId = await _cacheProvider.Get<string>(resourceKey);
        if (userId != null)
        {
          var idKey = UserIdCacheKey(userId);
          var user = await _cacheProvider.Get<RulesengineUser>(idKey);
          if (user != null)
          {
            return user;
          }
        }
      }
      return null;
    }
    
    /// <summary>
    /// Updates company metrics based on a tracked event. This method retrieves the company
    /// from cache, creates a deep copy, increments the metric value if there's a metric matching 
    /// for the matching event type, and then recaches the updated company data.
    /// Uses per-company locking to prevent concurrent modifications.
    /// </summary>
    /// <param name="eventBody">The event tracking request containing company keys and event details</param>
    /// <returns>Boolean indicating if the metrics were successfully updated</returns>
    public async Task<bool> UpdateCompanyMetricsAsync(EventBodyTrack eventBody)
    {
        if (eventBody == null)
        {
            _logger.LogError("Event body cannot be null");
            return false;
        }

        if (eventBody.Company == null || eventBody.Company.Count == 0)
        {
            _logger.LogError("No keys provided for company lookup");
            return false;
        }

        long quantity = eventBody.Quantity ?? 1;
        if (quantity == 0)
        {
            return false;
        }

        // Get the company-specific lock to prevent concurrent modifications
        var companyLock = GetCompanyLock(eventBody.Company);
        
        try
        {
            // Wait for the lock with a reasonable timeout to prevent deadlocks
            if (!await companyLock.WaitAsync(TimeSpan.FromSeconds(5)))
            {
                _logger.LogWarning("Timeout waiting for company lock during metrics update");
                return false;
            }

            try
            {
                // Get company from cache (inside the lock to ensure consistency)
                var company = await GetCompanyFromCache(eventBody.Company);
                if (company == null)
                {
                    return false;
                }

                // Create a deep copy of the company to avoid modifying the cached object directly
                var companyCopy = DeepCopyCompany(company);
                if (companyCopy == null)
                {
                    _logger.LogError("Failed to create deep copy of company");
                    return false;
                }

                // Update the metric value if it matches the event
                bool metricUpdated = false;
                foreach (var metric in companyCopy.Metrics)
                {
                    if (metric != null && metric.EventSubtype == eventBody.Event)
                    {
                        metric.Value += quantity;
                        metricUpdated = true;
                    }
                }

                if (!metricUpdated)
                {
                    _logger.LogDebug("No matching metric found for event {EventName}", eventBody.Event);
                    return false;
                }

                // Cache the updated company using two-layer approach (still inside the lock)
                try
                {
                    // The replicator writes these keys with its own TTL (none by default), so
                    // keep it rather than applying ours.
                    await WriteCompanyForKeys(companyCopy, keepTtl: _replicatorMode);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to cache company metrics");
                    return false;
                }

                return true;
            }
            finally
            {
                // Always release the lock
                companyLock.Release();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during company metrics update");
            return false;
        }
    }

    /// <summary>
    /// Synchronous version of UpdateCompanyMetricsAsync for backward compatibility.
    /// Uses per-company locking to prevent concurrent modifications.
    /// </summary>
    /// <param name="eventBody">The event tracking request containing company keys and event details</param>
    /// <returns>Boolean indicating if the metrics were successfully updated</returns>
    public bool UpdateCompanyMetrics(EventBodyTrack eventBody)
    {
        try
        {
            return UpdateCompanyMetricsAsync(eventBody).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in synchronous company metrics update");
            return false;
        }
    }    /// <summary>
    /// Creates a complete deep copy of a Company object and all its nested fields.
    /// This ensures that modifying the returned company won't affect the original cached object.
    /// All nested objects including Subscription, Metrics, and Traits are deep copied.
    /// </summary>
    /// <param name="company">The company to copy</param>
    /// <returns>A new independent copy of the company</returns>
    private RulesengineCompany? DeepCopyCompany(RulesengineCompany? company)
    {
        if (company == null)
        {
            return null;
        }

        return Merge.DeepCopyCompany(company);
    }


    private void CleanupPendingCompanyRequests(List<string> cacheKeys, TaskCompletionSource<RulesengineCompany?> waitTask)
    {
      lock (_pendingRequestsLock)
      {
        foreach (var cacheKey in cacheKeys)
        {
          if (_pendingCompanyRequests.TryGetValue(cacheKey, out var channels))
          {
            channels.Remove(waitTask);
            if (channels.Count == 0)
            {
              _pendingCompanyRequests.Remove(cacheKey);
            }
          }
        }
      }
    }

    private void CleanupPendingUserRequests(List<string> cacheKeys, TaskCompletionSource<RulesengineUser?> waitTask)
    {
      lock (_pendingRequestsLock)
      {
        foreach (var cacheKey in cacheKeys)
        {
          if (_pendingUserRequests.TryGetValue(cacheKey, out var channels))
          {
            channels.Remove(waitTask);
            if (channels.Count == 0)
            {
              _pendingUserRequests.Remove(cacheKey);
            }
          }
        }
      }
    }

    private async Task SendWebSocketMessageAsync(DataStreamRequest request, CancellationToken cancellationToken)
    {
      if (_webSocket.State != WebSocketState.Open)
      {
        throw new InvalidOperationException("WebSocket connection is not initialized");
      }

      var baseRequest = new DataStreamBaseRequest
      {
        Data = request
      };

      // Serialize the request to JSON
      var json = JsonSerializer.Serialize(baseRequest);
      var buffer = Encoding.UTF8.GetBytes(json);

      // Send the message
      await _webSocket.SendAsync(
          new ArraySegment<byte>(buffer),
          WebSocketMessageType.Text,
          true,
          cancellationToken);

    }

    /// <summary>
    /// Gets the cache version to use for cache keys.
    /// In replicator mode, uses the replicator-provided version if available.
    /// Otherwise, uses the SDK's generated model hash.
    /// </summary>
    private string GetCacheVersion()
    {
      var replicatorVersion = _cacheVersionProvider?.Invoke();
      _logger.LogDebug("Cache version provider returned: {ReplicatorVersion}", replicatorVersion ?? "(null)");
      
      if (!string.IsNullOrEmpty(replicatorVersion))
      {
        _logger.LogInformation("Using replicator cache version: {ReplicatorVersion}", replicatorVersion);
        return replicatorVersion;
      }
      
      var sdkVersion = SchemaVersionGenerator.GetGlobalSchemaVersion();
      _logger.LogInformation("Using SDK cache version: {SdkVersion}", sdkVersion);
      return sdkVersion;
    }

    private string FlagCacheKey(string key)
    {
      var schemaVersion = GetCacheVersion();
      return $"{CacheKeyPrefixFlags}:{schemaVersion}:{key.ToLowerInvariant()}";
    }

    private string ResourceKeyToCacheKey<T>(string resourceType, string key, string value)
    {
      var schemaVersion = GetCacheVersion();
      return $"{resourceType}:{schemaVersion}:{key.ToLowerInvariant()}:{value.ToLowerInvariant()}";
    }

    internal static Dictionary<string, string> CompanyIdKeys(string id) =>
      new Dictionary<string, string> { [CompanyIdKey] = id };

    private static string? CompanyIdFromKeys(IDictionary<string, string> keys)
    {
      if (keys.Count == 1 && keys.TryGetValue(CompanyIdKey, out var id) &&
          id != null && id.StartsWith(CompanyIdPrefix, StringComparison.Ordinal))
      {
        return id;
      }
      return null;
    }

    private string CompanyIdCacheKey(string id)
    {
      var schemaVersion = GetCacheVersion();
      return $"{CacheKeyPrefixCompany}:{schemaVersion}:{id}";
    }

    private string UserIdCacheKey(string id)
    {
      var schemaVersion = GetCacheVersion();
      return $"{CacheKeyPrefixUser}:{schemaVersion}:{id}";
    }

    private Task CacheCompanyForKeys(RulesengineCompany company) => WriteCompanyForKeys(company, keepTtl: false);

    private async Task WriteCompanyForKeys(RulesengineCompany company, bool keepTtl)
    {
      var idKey = CompanyIdCacheKey(company.Id);

      // Remove lookup cache entries for keys that no longer exist
      var existing = await _cacheProvider.Get<RulesengineCompany>(idKey);
      if (existing != null)
      {
        foreach (var oldKey in existing.Keys)
        {
          if (!company.Keys.ContainsKey(oldKey.Key) ||
              !string.Equals(company.Keys[oldKey.Key], oldKey.Value, StringComparison.OrdinalIgnoreCase))
          {
            var staleResourceKey = ResourceKeyToCacheKey<RulesengineCompany>(CacheKeyPrefixCompany, oldKey.Key, oldKey.Value);
            await _cacheProvider.Delete(staleResourceKey);
          }
        }
      }

      // Store the company object at the ID-based key
      await SetCompanyKey(idKey, company, keepTtl);

      // Store the company ID string at each resource key
      foreach (var key in company.Keys)
      {
        var resourceKey = ResourceKeyToCacheKey<RulesengineCompany>(CacheKeyPrefixCompany, key.Key, key.Value);
        await SetCompanyKey(resourceKey, company.Id, keepTtl);
      }
    }

    private ValueTask SetCompanyKey<T>(string key, T value, bool keepTtl) where T : notnull
    {
      if (keepTtl && _keepTtlCache != null)
      {
        return _keepTtlCache.SetKeepTtl(key, value);
      }
      return _cacheProvider.Set(key, value);
    }

    private async Task CacheUserForKeys(RulesengineUser user)
    {
      var idKey = UserIdCacheKey(user.Id);

      // Remove lookup cache entries for keys that no longer exist
      var existing = await _cacheProvider.Get<RulesengineUser>(idKey);
      if (existing != null)
      {
        foreach (var oldKey in existing.Keys)
        {
          if (!user.Keys.ContainsKey(oldKey.Key) ||
              !string.Equals(user.Keys[oldKey.Key], oldKey.Value, StringComparison.OrdinalIgnoreCase))
          {
            var staleResourceKey = ResourceKeyToCacheKey<RulesengineUser>(CacheKeyPrefixUser, oldKey.Key, oldKey.Value);
            await _cacheProvider.Delete(staleResourceKey);
          }
        }
      }

      // Store the user object at the ID-based key
      await _cacheProvider.Set(idKey, user);

      // Store the user ID string at each resource key
      foreach (var key in user.Keys)
      {
        var resourceKey = ResourceKeyToCacheKey<RulesengineUser>(CacheKeyPrefixUser, key.Key, key.Value);
        await _cacheProvider.Set(resourceKey, user.Id);
      }
    }

    /// <summary>
    /// Gets or creates a per-company lock for synchronizing updates to company data.
    /// This ensures that concurrent modifications to the same company are serialized.
    /// </summary>
    /// <param name="companyKeys">The company's keys to generate a unique lock identifier</param>
    /// <returns>A SemaphoreSlim for the specific company</returns>
    private SemaphoreSlim GetCompanyLock(IDictionary<string, string> companyKeys)
    {
      // Create a deterministic key based on all company keys
      var sortedKeys = companyKeys.OrderBy(kvp => kvp.Key).ToList();
      var lockKey = string.Join("|", sortedKeys.Select(kvp => $"{kvp.Key}:{kvp.Value}"));
      
      // Periodic cleanup to prevent memory leaks
      if (Interlocked.Increment(ref _lockCleanupCounter) % LOCK_CLEANUP_THRESHOLD == 0)
      {
        Task.Run(CleanupUnusedCompanyLocks); // Run cleanup in background
      }
      
      return _companyUpdateLocks.GetOrAdd(lockKey, _ => new SemaphoreSlim(1, 1));
    }

    /// <summary>
    /// Attempts to clean up unused company locks to prevent memory leaks.
    /// This should be called periodically or when the number of locks grows too large.
    /// </summary>
    private void CleanupUnusedCompanyLocks()
    {
      lock (_companyLockCleanupLock)
      {
        var locksToRemove = new List<string>();
        
        foreach (var kvp in _companyUpdateLocks)
        {
          var semaphore = kvp.Value;
          // If the semaphore has no waiters and is currently available, it's likely unused
          if (semaphore.CurrentCount == 1)
          {
            // Try to acquire the lock briefly to ensure it's really unused
            if (semaphore.Wait(0)) // Non-blocking wait
            {
              try
              {
                locksToRemove.Add(kvp.Key);
              }
              finally
              {
                semaphore.Release();
              }
            }
          }
        }
        
        // Remove unused locks
        foreach (var key in locksToRemove)
        {
          if (_companyUpdateLocks.TryRemove(key, out var removedSemaphore))
          {
            removedSemaphore.Dispose();
          }
        }
        
        if (locksToRemove.Count > 0)
        {
          _logger.LogDebug("Cleaned up {LockCount} unused company locks", locksToRemove.Count);
        }
      }
    }

    public void Dispose()
    {
      _cancellationTokenSource.Cancel();

      try
      {
        if (_webSocket.State == WebSocketState.Open)
        {
          // Create a CancellationTokenSource with timeout
          using var closeCts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

          // Try to close gracefully
          Task closeTask = _webSocket.CloseAsync(
              WebSocketCloseStatus.NormalClosure,
              "Closing",
              closeCts.Token);

          try
          {
            // Wait for completion or timeout asynchronously, but since Dispose() is synchronous,
            // we need to eventually block here, but with a clean timeout
            if (!closeTask.Wait(TimeSpan.FromSeconds(5)))
            {
              _logger.LogWarning("WebSocket close handshake timed out");
            }
          }
          catch (OperationCanceledException)
          {
            _logger.LogWarning("WebSocket close handshake was cancelled");
          }
          catch (AggregateException ex) when (ex.InnerExceptions.Any(e => e is OperationCanceledException))
          {
            _logger.LogWarning("WebSocket close handshake was cancelled");
          }

          // If it didn't close gracefully, abort
          if (_webSocket.State != WebSocketState.Closed)
          {
            _logger.LogWarning("WebSocket didn't close gracefully, aborting");
            _webSocket.Abort();
          }
        }
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error closing WebSocket connection");

        // Ensure we abort in case of errors
        try { _webSocket.Abort(); } catch { /* Ignore any errors during abort */ }
      }
      finally
      {
        _webSocket.Dispose();
        _reconnectSemaphore.Dispose();
        _cancellationTokenSource.Dispose();
        _readCancellationSource.Dispose();

        // Dispose lookup caches if they implement IDisposable
        if (_cacheProvider is IDisposable companyLookupDisposable)
          companyLookupDisposable.Dispose();
        if (_flagsCache is IDisposable userLookupDisposable)
          userLookupDisposable.Dispose();

        // Clean up company locks
        foreach (var lockEntry in _companyUpdateLocks)
        {
          lockEntry.Value.Dispose();
        }
        _companyUpdateLocks.Clear();

        // Release the WASM rules engine's native Wasmtime resources.
        _rulesEngine?.Dispose();
      }
    }
  }
}
