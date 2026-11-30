using Legado.Client.Combat;
using Legado.Client.Logic.Localization;
using Legado.Core.Combat.Abilities;
using NUnit.Framework;

namespace Legado.Client.Tests.EditMode
{
    /// <summary>Partes de PlayerCombat que no necesitan escena: claves de error y distancia.</summary>
    public sealed class PlayerCombatTests
    {
        [Test]
        public void ErrorKey_MapsEachFailureToItsLocalizationKey()
        {
            Assert.That(PlayerCombat.ErrorKey(AbilityUseResult.OnCooldown), Is.EqualTo("error.on_cooldown"));
            Assert.That(PlayerCombat.ErrorKey(AbilityUseResult.NoTarget), Is.EqualTo("error.no_target"));
            Assert.That(PlayerCombat.ErrorKey(AbilityUseResult.OutOfRange), Is.EqualTo("error.out_of_range"));
            Assert.That(PlayerCombat.ErrorKey(AbilityUseResult.AlreadyCasting), Is.EqualTo("error.already_casting"));
        }

        [Test]
        public void ErrorKey_IsNullForSuccess()
        {
            Assert.That(PlayerCombat.ErrorKey(AbilityUseResult.Started), Is.Null);
            Assert.That(PlayerCombat.ErrorKey(AbilityUseResult.Completed), Is.Null);
        }

        [Test]
        public void AllMessageKeys_ExistInSpanishAndEnglish()
        {
            var localizer = Localizer.FromEmbeddedResources();
            var keys = new[]
            {
                PlayerCombat.ErrorKey(AbilityUseResult.OnCooldown),
                PlayerCombat.ErrorKey(AbilityUseResult.NoTarget),
                PlayerCombat.ErrorKey(AbilityUseResult.OutOfRange),
                PlayerCombat.ErrorKey(AbilityUseResult.AlreadyCasting),
                PlayerCombat.CastInterruptedKey,
            };
            foreach (var language in new[] { "es", "en" })
            {
                localizer.Language = language;
                foreach (var key in keys)
                    Assert.That(localizer.Get(key), Is.Not.EqualTo("[" + key + "]"), language + ": " + key);
            }
        }

        [Test]
        public void HorizontalDistance_IgnoresHeight()
        {
            var d = PlayerCombat.HorizontalDistance(new UnityEngine.Vector3(0f, 0f, 0f), new UnityEngine.Vector3(3f, 1f, 4f));

            Assert.That(d, Is.EqualTo(5.0).Within(1e-6));
        }
    }
}
