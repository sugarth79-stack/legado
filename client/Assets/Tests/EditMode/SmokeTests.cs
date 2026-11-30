using Legado.Client.Logic.Localization;
using Legado.Core.Combat.Abilities;
using NUnit.Framework;

namespace Legado.Client.Tests.EditMode
{
    /// <summary>Comprueba que las DLL de reglas se cargan dentro de Unity.</summary>
    public sealed class SmokeTests
    {
        [Test]
        public void CoreDll_Loads()
        {
            Assert.That(typeof(CastController), Is.Not.Null);
        }

        [Test]
        public void ClientLogicDll_Loads()
        {
            Assert.That(typeof(Localizer), Is.Not.Null);
        }

        [Test]
        public void Localizer_FromEmbeddedResources_ReturnsText()
        {
            var text = Localizer.FromEmbeddedResources().Get("target.none");

            Assert.That(text, Is.Not.Null.And.Not.Empty);
            Assert.That(text, Is.Not.EqualTo("[target.none]"));
        }
    }
}
