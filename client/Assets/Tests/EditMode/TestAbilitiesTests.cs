using Legado.Client.Logic.Localization;
using Legado.Client.Provisional;
using Legado.Core.Combat.Abilities;
using NUnit.Framework;

namespace Legado.Client.Tests.EditMode
{
    /// <summary>
    /// TestAbilities reexpone las habilidades de ProvisionalValues (no las redefine) y coincide con la
    /// tabla "Habilidades de prueba (PROVISIONALES)" del spec del cliente Unity.
    /// </summary>
    public sealed class TestAbilitiesTests
    {
        [Test]
        public void ReexposesTheSameInstancesAsProvisionalValues()
        {
            Assert.That(TestAbilities.BasicAttack, Is.SameAs(ProvisionalValues.TestBasicAttack));
            Assert.That(TestAbilities.HeavyStrike, Is.SameAs(ProvisionalValues.TestHeavyStrike));
            Assert.That(TestAbilities.Shot, Is.SameAs(ProvisionalValues.TestShot));
            Assert.That(TestAbilities.All, Is.SameAs(ProvisionalValues.TestAbilities));
        }

        [Test]
        public void BasicAttack_MatchesSpecTable_WithRhythmAsCooldown()
        {
            AssertAbility(TestAbilities.BasicAttack, "test_basic_attack", 3.0, 0.0, 1.5, 5, false);
        }

        [Test]
        public void HeavyStrike_MatchesSpecTable()
        {
            AssertAbility(TestAbilities.HeavyStrike, "test_heavy_strike", 3.0, 0.0, 6.0, 20, false);
        }

        [Test]
        public void Shot_MatchesSpecTable()
        {
            AssertAbility(TestAbilities.Shot, "test_shot", 30.0, 2.0, 0.0, 15, true);
        }

        [Test]
        public void ActionBar_HasSixSlots_FirstThreeWithTestAbilities_RestEmpty()
        {
            Assert.That(TestAbilities.ActionBarSlotCount, Is.EqualTo(6));
            Assert.That(TestAbilities.ForSlot(0), Is.SameAs(TestAbilities.BasicAttack));
            Assert.That(TestAbilities.ForSlot(1), Is.SameAs(TestAbilities.HeavyStrike));
            Assert.That(TestAbilities.ForSlot(2), Is.SameAs(TestAbilities.Shot));
            Assert.That(TestAbilities.ForSlot(3), Is.Null);
            Assert.That(TestAbilities.ForSlot(4), Is.Null);
            Assert.That(TestAbilities.ForSlot(5), Is.Null);
            Assert.That(TestAbilities.ForSlot(-1), Is.Null);
            Assert.That(TestAbilities.ForSlot(6), Is.Null);
        }

        [Test]
        public void NameKey_FollowsLocalizationConvention()
        {
            Assert.That(TestAbilities.NameKey(TestAbilities.Shot), Is.EqualTo("ability.test_shot.name"));
        }

        [Test]
        public void NameKeys_ExistInSpanishAndEnglish_WithSpecNames()
        {
            var localizer = Localizer.FromEmbeddedResources();

            localizer.Language = "es";
            Assert.That(localizer.Get(TestAbilities.NameKey(TestAbilities.BasicAttack)), Is.EqualTo("Ataque básico"));
            Assert.That(localizer.Get(TestAbilities.NameKey(TestAbilities.HeavyStrike)), Is.EqualTo("Golpe fuerte"));
            Assert.That(localizer.Get(TestAbilities.NameKey(TestAbilities.Shot)), Is.EqualTo("Disparo"));

            localizer.Language = "en";
            Assert.That(localizer.Get(TestAbilities.NameKey(TestAbilities.BasicAttack)), Is.EqualTo("Basic attack"));
            Assert.That(localizer.Get(TestAbilities.NameKey(TestAbilities.HeavyStrike)), Is.EqualTo("Heavy strike"));
            Assert.That(localizer.Get(TestAbilities.NameKey(TestAbilities.Shot)), Is.EqualTo("Shot"));
        }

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
    }
}
