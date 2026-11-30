using System.Linq;
using Legado.Client.Provisional;
using Legado.Core.Combat.Abilities;
using NUnit.Framework;

namespace Legado.Client.Tests.EditMode
{
    /// <summary>Los valores provisionales coinciden con la tabla del spec del cliente Unity.</summary>
    public sealed class ProvisionalValuesTests
    {
        private static void AssertAbility(AbilityDefinition a, string id, double range, double castTime,
            double cooldown, int damage, bool interruptedByMovement)
        {
            Assert.That(a.Id, Is.EqualTo(id));
            Assert.That(a.Range, Is.EqualTo(range));
            Assert.That(a.CastTime, Is.EqualTo(castTime));
            Assert.That(a.Cooldown, Is.EqualTo(cooldown));
            Assert.That(a.Damage, Is.EqualTo(damage));
            Assert.That(a.InterruptedByMovement, Is.EqualTo(interruptedByMovement));
        }

        [Test]
        public void BasicAttack_MatchesSpec_WithRhythmAsCooldown()
        {
            Assert.That(ProvisionalValues.BasicAttackRhythmSeconds, Is.EqualTo(1.5));
            AssertAbility(ProvisionalValues.TestBasicAttack, "test_basic_attack", 3.0, 0.0, 1.5, 5, false);
        }

        [Test]
        public void HeavyStrike_MatchesSpec()
        {
            AssertAbility(ProvisionalValues.TestHeavyStrike, "test_heavy_strike", 3.0, 0.0, 6.0, 20, false);
        }

        [Test]
        public void Shot_MatchesSpec()
        {
            AssertAbility(ProvisionalValues.TestShot, "test_shot", 30.0, 2.0, 0.0, 15, true);
        }

        [Test]
        public void TestAbilities_AreInKeyOrder()
        {
            var ids = ProvisionalValues.TestAbilities.Select(a => a.Id).ToArray();

            Assert.That(ids, Is.EqualTo(new[] { "test_basic_attack", "test_heavy_strike", "test_shot" }));
        }

        [Test]
        public void Dummy_AndTargeting_MatchSpec()
        {
            Assert.That(ProvisionalValues.DummyMaxHealth, Is.EqualTo(500));
            Assert.That(ProvisionalValues.DummyRegenDelaySeconds, Is.EqualTo(5.0));
            Assert.That(ProvisionalValues.DummyDistanceMeters, Is.EqualTo(10f));
            Assert.That(ProvisionalValues.TargetingMaxRangeMeters, Is.EqualTo(40.0));
            Assert.That(ProvisionalValues.TargetingConeDegrees, Is.EqualTo(90.0));
        }

        [Test]
        public void Movement_MatchesPlan()
        {
            Assert.That(ProvisionalValues.MoveSpeedMetersPerSecond, Is.EqualTo(6f));
            Assert.That(ProvisionalValues.TurnSpeedDegreesPerSecond, Is.EqualTo(180f));
            Assert.That(ProvisionalValues.GravityMetersPerSecondSquared, Is.LessThan(0f));
            Assert.That(ProvisionalValues.JumpSpeedMetersPerSecond, Is.GreaterThan(0f));
        }

        [Test]
        public void DummyNameKey_ExistsInLocalization()
        {
            var localizer = Legado.Client.Logic.Localization.Localizer.FromEmbeddedResources();
            foreach (var language in new[] { "es", "en" })
            {
                localizer.Language = language;
                var text = localizer.Get(ProvisionalValues.DummyNameKey);
                Assert.That(text, Is.Not.EqualTo("[" + ProvisionalValues.DummyNameKey + "]"), language);
            }
        }
    }
}
