using System.Reflection;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using SchematicHQ.Client.Datastream;
using SchematicHQ.Client.RulesEngine;

namespace SchematicHQ.Client.Test.RulesEngine.Wasm
{
    [TestFixture]
    public class ParentMergeTests
    {
        private const string CreditId = "bcrd_AbCdEf";
        private const string ParentId = "comp_parent";

        private WasmRulesEngine _engine = null!;

        [SetUp]
        public void SetUp()
        {
            _engine = new WasmRulesEngine(NullLogger.Instance);
            _engine.Initialize();
        }

        [TearDown]
        public void TearDown() => _engine.Dispose();

        private void RequireParentMerge()
        {
            if (!_engine.SupportsParent)
            {
                Assert.Ignore("Needs a rules engine that exports mergeParentCombined (v0.12.0)");
            }
        }

        private static RulesengineCompany Parse(string json) =>
            JsonSerializer.Deserialize<RulesengineCompany>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                TypeInfoResolver = CompanyParent.Resolver(),
            })!;

        private static string Entitlement(double remaining, double total, double used) => $$"""
            {"feature_id":"feat_1","feature_key":"feature-1","value_type":"credit","credit_id":"{{CreditId}}",
             "credit_remaining":{{remaining}},"credit_reserved":0,"credit_settled":{{remaining}},
             "credit_total":{{total}},"credit_used":{{used}}}
            """;

        private static RulesengineCompany Child() => Parse($$"""
            {"id":"comp_child","account_id":"acct_1","environment_id":"env_1","parent_id":"{{ParentId}}",
             "keys":{"external_id":"ext_child","CamelKey":"kept"},
             "credit_balances":{"{{CreditId}}":2,"cred_child_only":12},
             "entitlements":[{{Entitlement(2, 10, 8)}}]}
            """);

        private static RulesengineCompany Parent(string id = ParentId) => Parse($$"""
            {"id":"{{id}}","account_id":"acct_1","environment_id":"env_1",
             "credit_balances":{"{{CreditId}}":100,"cred_parent_only":7},
             "entitlements":[{{Entitlement(100, 100, 0)}}]}
            """);

        private static RulesengineFlag CreditFlag() => new()
        {
            Id = "flag_feature-1",
            AccountId = "acct_1",
            EnvironmentId = "env_1",
            Key = "feature-1",
            DefaultValue = false,
            Rules = new List<RulesengineRule>
            {
                new()
                {
                    Id = "rule_entitlement",
                    AccountId = "acct_1",
                    EnvironmentId = "env_1",
                    Name = "credit entitlement",
                    RuleType = RulesengineRuleType.PlanEntitlement,
                    Priority = 1,
                    Value = true,
                    Conditions = new List<RulesengineCondition>
                    {
                        new()
                        {
                            Id = "cond_credit",
                            AccountId = "acct_1",
                            EnvironmentId = "env_1",
                            ConditionType = RulesengineConditionType.Credit,
                            Operator = RulesengineComparableOperator.Lt,
                            ResourceIds = new List<string>(),
                            TraitValue = string.Empty,
                            CreditId = CreditId,
                            ConsumptionRate = 5,
                        },
                    },
                    ConditionGroups = new List<RulesengineConditionGroup>(),
                },
            },
        };

        [Test]
        public void AParentLetsACheckPassThatTheChildAloneFails()
        {
            RequireParentMerge();

            var alone = _engine.CheckFlag(Child(), null, CreditFlag());
            var pooled = _engine.CheckFlag(Child(), null, CreditFlag(), null, Parent());

            Assert.That(alone.Value, Is.False);
            Assert.That(pooled.Value, Is.True);
            Assert.That(pooled.Entitlement!.CreditRemaining, Is.EqualTo(102));
        }

        [Test]
        public void MergedCompanyIsAPooledCopyInTheWireShape()
        {
            RequireParentMerge();
            var child = Child();

            var merged = _engine.MergeParent(child, Parent());

            Assert.That(merged.GetParentId(), Is.Null);
            Assert.That(merged.CreditBalances, Is.EquivalentTo(new Dictionary<string, double>
            {
                [CreditId] = 102,
                ["cred_child_only"] = 12,
                ["cred_parent_only"] = 7,
            }));
            Assert.That(merged.Keys, Is.EquivalentTo(new Dictionary<string, string>
            {
                ["external_id"] = "ext_child",
                ["CamelKey"] = "kept",
            }));
            var entitlement = merged.Entitlements!.Single();
            Assert.That(entitlement.CreditId, Is.EqualTo(CreditId));
            Assert.That(entitlement.CreditRemaining, Is.EqualTo(102));
            Assert.That(entitlement.ValueType, Is.EqualTo(RulesengineEntitlementValueType.Credit));
            Assert.That(child.CreditBalances[CreditId], Is.EqualTo(2));
            Assert.That(child.GetParentId(), Is.EqualTo(ParentId));
        }

        [Test]
        public void MergedCompanyChecksAsTheChildWithItsParent()
        {
            RequireParentMerge();
            var merged = _engine.MergeParent(Child(), Parent());

            var viaMerge = _engine.CheckFlag(merged, null, CreditFlag());
            var viaEnvelope = _engine.CheckFlag(Child(), null, CreditFlag(), null, Parent());

            Assert.That(viaMerge.Value, Is.True);
            Assert.That(viaMerge.Value, Is.EqualTo(viaEnvelope.Value));
            Assert.That(viaMerge.Entitlement!.CreditRemaining, Is.EqualTo(viaEnvelope.Entitlement!.CreditRemaining));
        }

        [Test]
        public void MergingTheMergedCompanyAgainChangesNothing()
        {
            RequireParentMerge();
            var once = _engine.MergeParent(Child(), Parent());

            var twice = _engine.MergeParent(once, Parent());

            Assert.That(twice.CreditBalances, Is.EquivalentTo(once.CreditBalances));
            Assert.That(twice.Entitlements!.Single().CreditRemaining, Is.EqualTo(102));
        }

        [Test]
        public void ACompanyThatIsNotTheParentFails()
        {
            RequireParentMerge();

            Assert.Throws<InvalidOperationException>(() =>
                _engine.CheckFlag(Child(), null, CreditFlag(), null, Parent("comp_stranger")));
            Assert.Throws<InvalidOperationException>(() => _engine.MergeParent(Child(), Parent("comp_stranger")));
        }

        [Test]
        public void WithoutTheExportAParentIsRefused()
        {
            typeof(WasmRulesEngine)
                .GetField("_mergeParent", BindingFlags.NonPublic | BindingFlags.Instance)!
                .SetValue(_engine, null);

            Assert.That(_engine.SupportsParent, Is.False);
            Assert.Throws<InvalidOperationException>(() =>
                _engine.CheckFlag(Child(), null, CreditFlag(), null, Parent()));
            Assert.Throws<InvalidOperationException>(() => _engine.MergeParent(Child(), Parent()));
            Assert.That(_engine.CheckFlag(Child(), null, CreditFlag()).Value, Is.False);
        }
    }
}
