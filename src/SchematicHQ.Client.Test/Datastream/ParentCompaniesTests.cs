using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.WebSockets;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using NUnit.Framework;
using SchematicHQ.Client.Cache;
using SchematicHQ.Client.Core;
using SchematicHQ.Client.Datastream;
using SchematicHQ.Client.Leases;
using SchematicHQ.Client.RulesEngine;
using SchematicHQ.Client.Test.Datastream.Mocks;
using WireMock.Server;
using WireMockRequest = WireMock.RequestBuilders.Request;
using WireMockResponse = WireMock.ResponseBuilders.Response;

namespace SchematicHQ.Client.Test.Datastream
{
    [TestFixture]
    public class ParentCompaniesTests
    {
        private const string ChildId = "comp_child";
        private const string ParentId = "comp_parent";
        private const string OtherParentId = "comp_parent_2";
        private const string CreditId = "credit-pooled";
        private const string FlagKey = "pooled-credit-flag";
        private const double Rate = 5;

        private static readonly Dictionary<string, string> ChildKeys = new() { ["company_id"] = "child" };
        private static readonly Dictionary<string, string> ParentKeys = new() { ["id"] = ParentId };

        private static JsonObject Company(string id, string key, string? parentId, double balance)
        {
            var company = new JsonObject
            {
                ["id"] = id,
                ["account_id"] = "acct",
                ["environment_id"] = "env",
                ["keys"] = new JsonObject { ["company_id"] = key },
                ["credit_balances"] = new JsonObject { [CreditId] = balance },
                ["entitlements"] = new JsonArray(new JsonObject
                {
                    ["credit_id"] = CreditId,
                    ["credit_remaining"] = balance,
                    ["feature_id"] = "feat_pooled",
                    ["feature_key"] = FlagKey,
                    ["value_type"] = "credit",
                }),
            };
            if (parentId != null)
            {
                company["parent_id"] = parentId;
            }
            return company;
        }

        private static JsonObject Child(double balance, string? parentId = ParentId) =>
            Company(ChildId, "child", parentId, balance);

        private static JsonObject Parent(double balance, string id = ParentId) =>
            Company(id, id == ParentId ? "parent" : "parent-2", null, balance);

        private static DataStreamResponse Full(JsonObject company) => new()
        {
            MessageType = MessageType.Full,
            EntityType = SchematicHQ.Client.Datastream.EntityType.Company,
            Data = JsonDocument.Parse(company.ToJsonString()).RootElement,
        };

        private static DataStreamResponse Partial(string id, JsonObject fields) => new()
        {
            MessageType = MessageType.Partial,
            EntityType = SchematicHQ.Client.Datastream.EntityType.Company,
            EntityId = id,
            Data = JsonDocument.Parse(fields.ToJsonString()).RootElement,
        };

        private static DataStreamResponse Error(Dictionary<string, string> keys) => new()
        {
            MessageType = MessageType.Error,
            Data = JsonDocument.Parse(JsonSerializer.Serialize(new DataStreamError
            {
                Error = "company not found",
                Keys = keys,
                EntityType = SchematicHQ.Client.Datastream.EntityType.Company,
            })).RootElement,
        };

        private static RulesengineFlag CreditFlag() => new()
        {
            Id = "flag_pooled",
            AccountId = "acct",
            EnvironmentId = "env",
            Key = FlagKey,
            DefaultValue = false,
            Rules = new List<RulesengineRule>
            {
                new()
                {
                    Id = "rule_credit",
                    AccountId = "acct",
                    EnvironmentId = "env",
                    Name = "credit balance",
                    RuleType = RulesengineRuleType.Standard,
                    Priority = 1,
                    Value = true,
                    Conditions = new List<RulesengineCondition>
                    {
                        new()
                        {
                            Id = "cond_credit",
                            AccountId = "acct",
                            EnvironmentId = "env",
                            ConditionType = RulesengineConditionType.Credit,
                            Operator = RulesengineComparableOperator.Lt,
                            ResourceIds = new List<string>(),
                            TraitValue = string.Empty,
                            CreditId = CreditId,
                            ConsumptionRate = Rate,
                        },
                    },
                    ConditionGroups = new List<RulesengineConditionGroup>(),
                },
            },
        };

        private static void RequireParentMerge(DatastreamClient client)
        {
            if (!client.CanPoolParent)
            {
                Assert.Ignore("Needs a rules engine that exports mergeParentCombined (v0.12.0)");
            }
        }

        private sealed class Harness : IDisposable
        {
            private readonly SemaphoreSlim _reader = new(1, 1);
            private readonly Action<bool> _setConnected;

            public MockWebSocket Socket { get; } = new();
            public DatastreamClient Client { get; }
            public DatastreamClientAdapter Adapter { get; }
            public FakeLogger Logger { get; } = new();
            public BlockingCollection<Dictionary<string, string>> Requests { get; } = new();

            public Harness(Func<Dictionary<string, string>, DataStreamResponse?>? answer = null)
            {
                var cache = new LocalCache();
                Socket.SetState(WebSocketState.Open);
                Adapter = new DatastreamClientAdapter("wss://test.example.com", Logger, "test-api-key", cache, new DatastreamOptions());

                var tracker = typeof(DatastreamClientAdapter)
                    .GetField("_connectionTracker", BindingFlags.NonPublic | BindingFlags.Instance)!
                    .GetValue(Adapter)!;
                var update = tracker.GetType().GetMethod("UpdateConnectionState")!;
                _setConnected = connected => update.Invoke(tracker, new object[] { connected });

                Client = new DatastreamClient("wss://test.example.com", Logger, "test-api-key", _setConnected, cache, null, Socket);
                var clientField = typeof(DatastreamClientAdapter).GetField("_client", BindingFlags.NonPublic | BindingFlags.Instance)!;
                ((DatastreamClient)clientField.GetValue(Adapter)!).Dispose();
                clientField.SetValue(Adapter, Client);
                _setConnected(true);

                Socket.OnSendAsync = (buffer, _, _, _) =>
                {
                    var json = Encoding.UTF8.GetString(buffer.Array!, buffer.Offset, buffer.Count);
                    var request = JsonSerializer.Deserialize<DataStreamBaseRequest>(json);
                    if (request?.Data.EntityType != SchematicHQ.Client.Datastream.EntityType.Company)
                    {
                        return;
                    }
                    var keys = request.Data.Keys!;
                    Requests.Add(keys);
                    var reply = answer?.Invoke(keys);
                    if (reply != null)
                    {
                        _ = Task.Run(() => Deliver(reply));
                    }
                };

                Deliver(new DataStreamResponse
                {
                    MessageType = MessageType.Full,
                    EntityType = SchematicHQ.Client.Datastream.EntityType.Flag,
                    Data = JsonDocument.Parse(JsonSerializer.Serialize(CreditFlag())).RootElement,
                }).GetAwaiter().GetResult();
            }

            public async Task Deliver(DataStreamResponse message)
            {
                await _reader.WaitAsync();
                try
                {
                    await (Task)typeof(DatastreamClient)
                        .GetMethod("HandleMessageResponse", BindingFlags.NonPublic | BindingFlags.Instance)!
                        .Invoke(Client, new object?[] { message })!;
                }
                finally
                {
                    _reader.Release();
                }
            }

            public void Disconnect()
            {
                Socket.SetState(WebSocketState.Closed);
                _setConnected(false);
            }

            public void AwaitRequest(Dictionary<string, string> keys)
            {
                var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(2);
                while (DateTime.UtcNow < deadline)
                {
                    if (Requests.TryTake(out var got, TimeSpan.FromMilliseconds(50)) &&
                        got.Count == keys.Count && !got.Except(keys).Any())
                    {
                        return;
                    }
                }
                Assert.Fail($"No company request with keys {JsonSerializer.Serialize(keys)}");
            }

            public async Task AwaitCached(Dictionary<string, string> keys, Func<RulesengineCompany, bool>? until = null)
            {
                var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(2);
                while (DateTime.UtcNow < deadline)
                {
                    var company = await Adapter.GetCachedCompanyWithoutParent(keys);
                    if (company != null && (until == null || until(company)))
                    {
                        return;
                    }
                    await Task.Delay(10);
                }
                Assert.Fail($"No cached company for keys {JsonSerializer.Serialize(keys)}");
            }

            public async Task<bool> Check() =>
                (await Adapter.CheckFlag(new CheckFlagRequestBody { Company = ChildKeys }, FlagKey)).Value;

            public async Task PushChildAndParent(double childBalance, double parentBalance)
            {
                await Deliver(Full(Child(childBalance)));
                AwaitRequest(ParentKeys);
                await Deliver(Full(Parent(parentBalance)));
                await AwaitCached(ParentKeys);
            }

            public void Dispose() => Adapter.Close();
        }

        [Test]
        public void GeneratedCompanyModelStillLacksParentId()
        {
            Assert.That(typeof(RulesengineCompany).GetProperty("ParentId"), Is.Null,
                "Regeneration added parent_id; read it from the property in CompanyParent");
        }

        [Test]
        public async Task ChildCompanySubscribesToParentById()
        {
            using var h = new Harness();

            await h.Deliver(Full(Child(2)));

            h.AwaitRequest(ParentKeys);
        }

        [Test]
        public async Task SiblingsShareOneParentRequest()
        {
            using var h = new Harness();

            await h.Deliver(Full(Child(2)));
            await h.Deliver(Full(Company("comp_sibling", "sibling", ParentId, 3)));
            await h.AwaitCached(new Dictionary<string, string> { ["company_id"] = "sibling" });
            await Task.Delay(300);

            var parentRequests = h.Requests.Count(keys => keys.Count == 1 && keys.GetValueOrDefault("id") == ParentId);
            Assert.That(parentRequests, Is.EqualTo(1));
        }

        [Test]
        public async Task ChildMessageDoesNotWaitForTheParent()
        {
            using var h = new Harness();

            var watch = Stopwatch.StartNew();
            await h.Deliver(Full(Child(2)));
            watch.Stop();

            h.AwaitRequest(ParentKeys);
            Assert.That(watch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(1)));
        }

        [Test]
        public async Task CachedParentIsNotRequestedAgain()
        {
            using var h = new Harness();
            await h.Deliver(Full(Parent(100)));
            await h.AwaitCached(ParentKeys);

            await h.Deliver(Full(Child(2)));
            await h.AwaitCached(ChildKeys);
            await Task.Delay(200);
            if (h.Client.CanPoolParent)
            {
                await h.Check();
            }

            Assert.That(h.Requests, Is.Empty);
        }

        [Test]
        public async Task CheckPoolsParentCreditsOnceTheParentArrives()
        {
            using var h = new Harness();
            RequireParentMerge(h.Client);
            await h.Deliver(Full(Child(2)));
            h.AwaitRequest(ParentKeys);
            await h.AwaitCached(ChildKeys);

            var own = await h.Adapter.Evaluate(await h.Adapter.GetCachedCompanyWithoutParent(ChildKeys), null, CreditFlag());
            Assert.That(own.Value, Is.False);

            await h.Deliver(Full(Parent(100)));
            await h.AwaitCached(ParentKeys);

            Assert.That(await h.Check(), Is.True);
        }

        [Test]
        public async Task CheckPoolsAParentHoldingOnlyPacks()
        {
            using var h = new Harness();
            RequireParentMerge(h.Client);
            var parent = Parent(100);
            parent["subscription"] = new JsonObject
            {
                ["id"] = "sub_parent",
                ["period_start"] = "2026-12-01T00:00:00Z",
                ["period_end"] = "2027-01-01T00:00:00Z",
            };

            await h.Deliver(Full(Child(2)));
            h.AwaitRequest(ParentKeys);
            await h.Deliver(Full(parent));
            await h.AwaitCached(ParentKeys);

            Assert.That(await h.Check(), Is.True);
        }

        [Test]
        public async Task CachedChildKeepsItsOwnCreditsAfterAPooledCheck()
        {
            using var h = new Harness();
            RequireParentMerge(h.Client);
            await h.PushChildAndParent(2, 100);

            Assert.That(await h.Check(), Is.True);

            var pooled = await h.Adapter.ResolveCompany(ChildKeys);
            Assert.That(pooled!.CreditBalances[CreditId], Is.EqualTo(102));
            Assert.That(pooled.Entitlements!.Single().CreditRemaining, Is.EqualTo(102));
            Assert.That(pooled.GetParentId(), Is.Null);
            Assert.That((await h.Adapter.GetCachedCompany(ChildKeys))!.CreditBalances[CreditId], Is.EqualTo(102));

            var stored = await h.Adapter.GetCachedCompanyWithoutParent(ChildKeys);
            Assert.That(stored!.CreditBalances[CreditId], Is.EqualTo(2));
            Assert.That(stored.Entitlements!.Single().CreditRemaining, Is.EqualTo(2));
            Assert.That(stored.GetParentId(), Is.EqualTo(ParentId));
        }

        [Test]
        public async Task ParentUpdateChangesTheChildsNextCheck()
        {
            using var h = new Harness();
            RequireParentMerge(h.Client);
            await h.PushChildAndParent(2, 100);
            Assert.That(await h.Check(), Is.True);

            await h.Deliver(Partial(ParentId, new JsonObject
            {
                ["credit_balances"] = new JsonObject { [CreditId] = 1 },
            }));

            Assert.That(await h.Check(), Is.False);
            var pooled = await h.Adapter.ResolveCompany(ChildKeys);
            Assert.That(pooled!.CreditBalances[CreditId], Is.EqualTo(3));
        }

        [Test]
        public async Task FullChildMessageMovingToAnotherParentPoolsTheNewParent()
        {
            using var h = new Harness();
            RequireParentMerge(h.Client);
            await h.PushChildAndParent(2, 100);
            Assert.That(await h.Check(), Is.True);

            await h.Deliver(Full(Child(2, OtherParentId)));
            h.AwaitRequest(new Dictionary<string, string> { ["id"] = OtherParentId });
            await h.Deliver(Full(Parent(1, OtherParentId)));

            Assert.That(await h.Check(), Is.False);
            var pooled = await h.Adapter.ResolveCompany(ChildKeys);
            Assert.That(pooled!.CreditBalances[CreditId], Is.EqualTo(3));
            Assert.That(pooled.Entitlements!.Single().CreditRemaining, Is.EqualTo(3));
        }

        [Test]
        public async Task PartialChildMessageMovingToAnotherParentPoolsTheNewParent()
        {
            using var h = new Harness();
            RequireParentMerge(h.Client);
            await h.PushChildAndParent(2, 100);
            Assert.That(await h.Check(), Is.True);

            await h.Deliver(Partial(ChildId, new JsonObject { ["parent_id"] = OtherParentId }));
            h.AwaitRequest(new Dictionary<string, string> { ["id"] = OtherParentId });
            await h.Deliver(Full(Parent(1, OtherParentId)));

            Assert.That(await h.Check(), Is.False);
            Assert.That((await h.Adapter.ResolveCompany(ChildKeys))!.CreditBalances[CreditId], Is.EqualTo(3));
        }

        [Test]
        public async Task FullChildMessageDroppingItsParentEvaluatesOwnCredits()
        {
            using var h = new Harness();
            RequireParentMerge(h.Client);
            await h.PushChildAndParent(2, 100);
            Assert.That(await h.Check(), Is.True);

            await h.Deliver(Full(Child(2, parentId: null)));

            Assert.That(await h.Check(), Is.False);
            var company = await h.Adapter.ResolveCompany(ChildKeys);
            Assert.That(company!.GetParentId(), Is.Null);
            Assert.That(company.CreditBalances[CreditId], Is.EqualTo(2));
            Assert.That(company.Entitlements!.Single().CreditRemaining, Is.EqualTo(2));
        }

        [Test]
        public async Task PartialChildMessageSettingAParentSubscribesToIt()
        {
            using var h = new Harness();
            await h.Deliver(Full(Child(2, parentId: null)));
            await h.AwaitCached(ChildKeys);
            Assert.That(h.Requests, Is.Empty);

            await h.Deliver(Partial(ChildId, new JsonObject { ["parent_id"] = ParentId }));

            h.AwaitRequest(ParentKeys);
            Assert.That((await h.Adapter.GetCachedCompanyWithoutParent(ChildKeys))!.GetParentId(), Is.EqualTo(ParentId));
        }

        [Test]
        public async Task PartialChildMessageClearingItsParentEvaluatesOwnCredits()
        {
            using var h = new Harness();
            await h.PushChildAndParent(2, 100);

            await h.Deliver(Partial(ChildId, new JsonObject { ["parent_id"] = null }));

            var stored = await h.Adapter.GetCachedCompanyWithoutParent(ChildKeys);
            Assert.That(stored!.GetParentId(), Is.Null);
            Assert.That(await h.Check(), Is.False);
            Assert.That((await h.Adapter.ResolveCompany(ChildKeys))!.CreditBalances[CreditId], Is.EqualTo(2));
        }

        [Test]
        public async Task ParentWithNoChildIsJustCached()
        {
            using var h = new Harness();

            await h.Deliver(Full(Parent(100)));

            await h.AwaitCached(ParentKeys);
            var parent = await h.Adapter.ResolveCompany(new Dictionary<string, string> { ["company_id"] = "parent" });
            Assert.That(parent!.CreditBalances[CreditId], Is.EqualTo(100));
            Assert.That(h.Requests, Is.Empty);
        }

        [Test]
        public async Task CheckFailsWhenTheParentTimesOut()
        {
            using var h = new Harness();
            await h.Deliver(Full(Child(2)));
            await h.AwaitCached(ChildKeys);

            var ex = Assert.ThrowsAsync<InvalidOperationException>(async () => await h.Check());

            Assert.That(ex!.Message, Does.Contain(ParentId));
            Assert.That(ex.InnerException, Is.InstanceOf<TimeoutException>());
        }

        [Test]
        public async Task CheckFailsWhenTheParentRequestErrors()
        {
            using var h = new Harness(keys => keys.GetValueOrDefault("id") == ParentId ? Error(keys) : null);
            await h.Deliver(Full(Child(2)));
            await h.AwaitCached(ChildKeys);

            var ex = Assert.ThrowsAsync<InvalidOperationException>(async () => await h.Check());

            Assert.That(ex!.Message, Does.Contain(ParentId).And.Contain("not found"));
        }

        [Test]
        public async Task CheckFailsWhenDisconnectedWithTheParentUncached()
        {
            using var h = new Harness();
            await h.Deliver(Full(Child(2)));
            await h.AwaitCached(ChildKeys);
            h.Disconnect();

            var ex = Assert.ThrowsAsync<InvalidOperationException>(async () => await h.Check());

            Assert.That(ex!.Message, Does.Contain(ParentId).And.Contain("not connected"));
        }

        [TestCase("timeout")]
        [TestCase("error")]
        [TestCase("disconnect")]
        public async Task ClientFallsBackToTheApiWhenTheParentCannotBeFetched(string cause)
        {
            using var h = new Harness(keys =>
                cause == "error" && keys.GetValueOrDefault("id") == ParentId ? Error(keys) : null);
            await h.Deliver(Full(Child(2)));
            await h.AwaitCached(ChildKeys);
            if (cause == "disconnect")
            {
                h.Disconnect();
            }
            var api = new FakeApiHandler();
            var schematic = SchematicWith(h, api);
            try
            {
                var bulk = await schematic.CheckFlags(company: ChildKeys, keys: new[] { FlagKey });
                var value = await schematic.CheckFlag(FlagKey, company: ChildKeys);

                Assert.That(bulk.Single().Value, Is.True);
                Assert.That(bulk.Single().Reason, Is.EqualTo("api"));
                Assert.That(value, Is.True);
                Assert.That(api.Paths, Is.EqualTo(new[] { "/flags/check" }));
            }
            finally
            {
                Detach(schematic);
                await schematic.Shutdown();
            }
        }

        [Test]
        public async Task EngineWithoutTheMergeExportRefusesAChildWithAParent()
        {
            using var h = new Harness();
            var engine = (WasmRulesEngine)typeof(DatastreamClient)
                .GetField("_rulesEngine", BindingFlags.NonPublic | BindingFlags.Instance)!
                .GetValue(h.Client)!;
            typeof(WasmRulesEngine)
                .GetField("_mergeParent", BindingFlags.NonPublic | BindingFlags.Instance)!
                .SetValue(engine, null);
            await h.PushChildAndParent(2, 100);

            Assert.ThrowsAsync<InvalidOperationException>(async () => await h.Check());
            Assert.ThrowsAsync<InvalidOperationException>(async () => await h.Adapter.ResolveCompany(ChildKeys));
            Assert.That((await h.Adapter.GetCachedCompany(ChildKeys))!.CreditBalances[CreditId], Is.EqualTo(2));

            var api = new FakeApiHandler();
            var schematic = SchematicWith(h, api);
            try
            {
                Assert.That(await schematic.CheckFlag(FlagKey, company: ChildKeys), Is.True);
                Assert.That(api.Paths, Is.EqualTo(new[] { $"/flags/{FlagKey}/check" }));
            }
            finally
            {
                Detach(schematic);
                await schematic.Shutdown();
            }
        }

        [Test]
        public async Task IdOnlyKeysReadTheCacheById()
        {
            using var h = new Harness();
            await h.Deliver(Full(Parent(100)));

            var byId = await h.Adapter.GetCachedCompanyWithoutParent(ParentKeys);
            var unprefixed = await h.Adapter.GetCachedCompanyWithoutParent(new Dictionary<string, string> { ["id"] = "parent" });
            var withAnotherKey = await h.Adapter.GetCachedCompanyWithoutParent(
                new Dictionary<string, string> { ["id"] = ParentId, ["domain"] = "example.com" });

            Assert.That(byId!.Id, Is.EqualTo(ParentId));
            Assert.That(unprefixed, Is.Null);
            Assert.That(withAnotherKey, Is.Null);
        }

        [Test]
        public async Task CompanyWithoutEntityKeysIsCachedById()
        {
            const string id = "comp_keyless";
            var keys = new Dictionary<string, string> { ["id"] = id };
            using var h = new Harness(requested => requested.GetValueOrDefault("id") == id
                ? Full(new JsonObject { ["id"] = id, ["account_id"] = "acct", ["environment_id"] = "env" })
                : null);

            var company = await h.Adapter.ResolveCompany(keys);

            Assert.That(company!.Id, Is.EqualTo(id));
            Assert.That((await h.Adapter.GetCachedCompany(keys))!.Id, Is.EqualTo(id));
        }

        [Test]
        public async Task CompanyWithNoParentMakesTheSameEngineCall()
        {
            using var h = new Harness();
            await h.Deliver(Full(Company("comp_solo", "solo", null, 2)));
            var company = await h.Adapter.GetCachedCompanyWithoutParent(new Dictionary<string, string> { ["company_id"] = "solo" });

            var envelope = WasmRulesEngine.CheckEnvelope(company, null, CreditFlag(), null, null);

            Assert.That(envelope.Select(p => p.Key), Is.EquivalentTo(new[] { "flag", "company" }));
            Assert.That(envelope["company"]!.AsObject().ContainsKey(CompanyParent.Field), Is.False);
            Assert.That(envelope["company"]!.ToJsonString(),
                Is.EqualTo(JsonUtils.SerializeToNode(company)!.ToJsonString()));
            Assert.That(await h.Adapter.GetCachedCompany(new Dictionary<string, string> { ["company_id"] = "solo" }), Is.SameAs(company));
            Assert.That((await h.Adapter.CheckFlag(new CheckFlagRequestBody
            {
                Company = new Dictionary<string, string> { ["company_id"] = "solo" },
            }, FlagKey)).Value, Is.False);
            Assert.That(h.Requests, Is.Empty);
        }

        [Test]
        public async Task ChildEnvelopeCarriesItsParentInTheChildsShape()
        {
            using var h = new Harness();
            await h.PushChildAndParent(2, 100);
            var child = await h.Adapter.GetCachedCompanyWithoutParent(ChildKeys);
            var parent = await h.Adapter.GetCachedCompanyWithoutParent(ParentKeys);

            var envelope = WasmRulesEngine.CheckEnvelope(child, null, CreditFlag(), null, parent);

            Assert.That(envelope["company"]![CompanyParent.Field]!.GetValue<string>(), Is.EqualTo(ParentId));
            Assert.That(envelope["parent"]!["id"]!.GetValue<string>(), Is.EqualTo(ParentId));
            Assert.That(envelope["parent"]!["credit_balances"]![CreditId]!.GetValue<double>(), Is.EqualTo(100));
            Assert.That(envelope["parent"]!.AsObject().Select(p => p.Key),
                Is.EquivalentTo(envelope["company"]!.AsObject().Select(p => p.Key).Where(k => k != CompanyParent.Field)));
        }

        [Test]
        public async Task RedisCacheSerializerRoundTripsParentId()
        {
            using var h = new Harness();
            await h.Deliver(Full(Child(2)));
            var company = await h.Adapter.GetCachedCompanyWithoutParent(ChildKeys);

            var json = JsonSerializer.Serialize(company, SchematicCacheSerializerDefaults.Options);
            var roundTripped = JsonSerializer.Deserialize<RulesengineCompany>(json, SchematicCacheSerializerDefaults.Options);
            var solo = Merge.DeepCopyCompany(company!);
            solo.SetParentId(null);
            var soloJson = JsonNode.Parse(JsonSerializer.Serialize(solo, SchematicCacheSerializerDefaults.Options))!;

            Assert.That(JsonNode.Parse(json)![CompanyParent.Field]!.GetValue<string>(), Is.EqualTo(ParentId));
            Assert.That(roundTripped!.GetParentId(), Is.EqualTo(ParentId));
            Assert.That(soloJson.AsObject().ContainsKey(CompanyParent.Field), Is.False);
        }

        [Test]
        public async Task PrewarmDoesNotWaitOnTheParent()
        {
            using var server = WireMockServer.Start();
            server
                .Given(WireMockRequest.Create().WithPath("/billing/credits/lease").UsingPost())
                .RespondWith(WireMockResponse.Create()
                    .WithStatusCode(200)
                    .WithHeader("Content-Type", "application/json")
                    .WithBody(JsonSerializer.Serialize(new
                    {
                        data = new
                        {
                            id = "lse_1",
                            company_id = ChildId,
                            credit_id = "ct_1",
                            granted_amount = 1000.0,
                            tracked_amount = 0.0,
                            expires_at = DateTime.UtcNow.AddMinutes(5),
                        },
                        @params = new { },
                    })));
            using var h = new Harness(keys => keys.GetValueOrDefault("company_id") == "child" ? Full(Child(2)) : null);
            var schematic = new Schematic("sch_test", new ClientOptions
            {
                BaseUrl = server.Url!,
                HttpClient = new HttpClient { BaseAddress = new Uri(server.Url!) },
                MaxRetries = 0,
                CacheProvider = new LocalCache(),
                EventBuffer = new NoopEventBuffer(),
                UseDatastream = true,
                CreditLeases = new CreditLeaseConfig
                {
                    Mode = CreditLeaseMode.Client,
                    PrewarmResolveTimeout = TimeSpan.FromSeconds(5),
                },
            });
            ReplicatorTestHarness.ReplaceAdapter(schematic, h.Adapter);
            try
            {
                var watch = Stopwatch.StartNew();
                await schematic.Prewarm(ChildKeys, new[] { "ct_1" });
                watch.Stop();

                var acquired = server.LogEntries
                    .Where(e => e.RequestMessage.Path == "/billing/credits/lease")
                    .Select(e => JsonDocument.Parse(e.RequestMessage.Body!).RootElement.GetProperty("company_id").GetString())
                    .ToList();
                Assert.That(acquired, Is.EqualTo(new[] { ChildId }));
                Assert.That(watch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(1.5)));
                h.AwaitRequest(ParentKeys);
            }
            finally
            {
                Detach(schematic);
                await schematic.Shutdown();
            }
        }

        private static (DatastreamClientAdapter Adapter, FakeLogger Logger) ReplicatorAdapter(params JsonObject[] companies)
        {
            var cache = new LocalCache();
            var logger = new FakeLogger();
            var adapter = new DatastreamClientAdapter("wss://test.example.com", logger, "test-api-key", cache,
                new DatastreamOptions(), replicatorMode: true, replicatorHealthUrl: "http://127.0.0.1:1/ready");
            var health = new FakeReplicatorHealthService { IsHealthy = true };
            ReplicatorTestHarness.SetReplicatorHealthService(adapter, health);

            var version = health.CacheVersion;
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                TypeInfoResolver = CompanyParent.Resolver(),
            };
            foreach (var json in companies)
            {
                var company = JsonSerializer.Deserialize<RulesengineCompany>(json.ToJsonString(), options)!;
                cache.Set($"company:{version}:{company.Id}", company).GetAwaiter().GetResult();
            }
            cache.Set($"flags:{version}:{FlagKey}", CreditFlag()).GetAwaiter().GetResult();
            return (adapter, logger);
        }

        [Test]
        public async Task ReplicatorModePoolsACachedParent()
        {
            var (adapter, _) = ReplicatorAdapter(Child(2), Parent(100));
            try
            {
                var childKeys = new Dictionary<string, string> { ["id"] = ChildId };
                if (!adapter.IsRulesEngineAvailable() || !InnerClient(adapter).CanPoolParent)
                {
                    Assert.Ignore("Needs a rules engine that exports mergeParentCombined (v0.12.0)");
                }

                var result = await adapter.CheckFlag(new CheckFlagRequestBody { Company = childKeys }, FlagKey);

                Assert.That(result.Value, Is.True);
                Assert.That((await adapter.GetCachedCompany(childKeys))!.CreditBalances[CreditId], Is.EqualTo(102));
                Assert.That((await adapter.ResolveCompany(childKeys))!.CreditBalances[CreditId], Is.EqualTo(102));
            }
            finally
            {
                adapter.Close();
            }
        }

        [Test]
        public async Task ReplicatorModeKeepsOwnCreditsWithoutACachedParent()
        {
            var (adapter, logger) = ReplicatorAdapter(Child(2));
            try
            {
                var childKeys = new Dictionary<string, string> { ["id"] = ChildId };

                var result = await adapter.CheckFlag(new CheckFlagRequestBody { Company = childKeys }, FlagKey);

                Assert.That(result.Value, Is.False);
                Assert.That(result.Error, Is.Null);
                Assert.That((await adapter.GetCachedCompany(childKeys))!.CreditBalances[CreditId], Is.EqualTo(2));
                Assert.That((await adapter.ResolveCompany(childKeys))!.CreditBalances[CreditId], Is.EqualTo(2));
                Assert.That(logger.HasLogEntry(LogLevel.Debug, $"Parent company '{ParentId}' is not cached"), Is.True);
            }
            finally
            {
                adapter.Close();
            }
        }

        private static void Detach(Schematic schematic) =>
            typeof(Schematic).GetField("_datastreamClient", BindingFlags.NonPublic | BindingFlags.Instance)!
                .SetValue(schematic, null);

        private static DatastreamClient InnerClient(DatastreamClientAdapter adapter) =>
            (DatastreamClient)typeof(DatastreamClientAdapter)
                .GetField("_client", BindingFlags.NonPublic | BindingFlags.Instance)!
                .GetValue(adapter)!;

        private static Schematic SchematicWith(Harness h, FakeApiHandler api)
        {
            var options = new ClientOptions
            {
                BaseUrl = "http://127.0.0.1:1",
                UseDatastream = true,
                CacheProvider = new LocalCache(),
                EventBuffer = new NoopEventBuffer(),
                MaxRetries = 0,
            };
            var schematic = new Schematic("test-api-key", options.WithHttpClient(new HttpClient(api)));
            ReplicatorTestHarness.ReplaceAdapter(schematic, h.Adapter);
            return schematic;
        }

        private sealed class FakeApiHandler : HttpMessageHandler
        {
            private readonly List<string> _paths = new();

            public IReadOnlyList<string> Paths
            {
                get { lock (_paths) return _paths.ToList(); }
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                var path = request.RequestUri!.AbsolutePath;
                lock (_paths) _paths.Add(path);

                string body;
                if (path == "/flags/check")
                {
                    body = $$$"""{"data":{"flags":[{"flag":"{{{FlagKey}}}","reason":"api","value":true}]},"params":{}}""";
                }
                else if (path == $"/flags/{FlagKey}/check")
                {
                    body = $$$"""{"data":{"flag":"{{{FlagKey}}}","reason":"api","value":true},"params":{}}""";
                }
                else
                {
                    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
                }

                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/json"),
                });
            }
        }
    }
}
