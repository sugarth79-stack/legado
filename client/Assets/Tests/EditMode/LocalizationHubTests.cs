using System;
using Legado.Client.Logic.Localization;
using Legado.Client.UI;
using NUnit.Framework;

namespace Legado.Client.Tests.EditMode
{
    /// <summary>LocalizationHub: idioma compartido por la interfaz y aviso a las vistas al cambiarlo.</summary>
    public sealed class LocalizationHubTests
    {
        [Test]
        public void CreateDefault_StartsInSpanish()
        {
            var hub = LocalizationHub.CreateDefault();

            Assert.That(hub.Language, Is.EqualTo("es"));
            Assert.That(hub.Get("target.none"), Is.EqualTo("Sin objetivo"));
        }

        [Test]
        public void SetLanguage_ChangesTexts_AndNotifiesEverySubscriberOnce()
        {
            var hub = LocalizationHub.CreateDefault();
            var first = 0;
            var second = 0;
            hub.LanguageChanged += () => first++;
            hub.LanguageChanged += () => second++;

            hub.SetLanguage("en");

            Assert.That(hub.Language, Is.EqualTo("en"));
            Assert.That(first, Is.EqualTo(1));
            Assert.That(second, Is.EqualTo(1));
        }

        [Test]
        public void Subscribers_ReadTheNewLanguageWhenRefreshing()
        {
            var hub = LocalizationHub.CreateDefault();
            string refreshed = null;
            hub.LanguageChanged += () => refreshed = hub.Get("target.none");

            hub.SetLanguage("en");
            Assert.That(refreshed, Is.EqualTo("No target"));

            hub.SetLanguage("es");
            Assert.That(refreshed, Is.EqualTo("Sin objetivo"));
        }

        [Test]
        public void SetLanguage_ToCurrentLanguage_DoesNotNotify()
        {
            var hub = LocalizationHub.CreateDefault();
            var raised = 0;
            hub.LanguageChanged += () => raised++;

            hub.SetLanguage("es");

            Assert.That(raised, Is.EqualTo(0));
        }

        [Test]
        public void SetLanguage_Unknown_Throws_AndKeepsLanguageWithoutNotifying()
        {
            var hub = LocalizationHub.CreateDefault();
            var raised = 0;
            hub.LanguageChanged += () => raised++;

            Assert.Throws<ArgumentException>(() => hub.SetLanguage("fr"));

            Assert.That(hub.Language, Is.EqualTo("es"));
            Assert.That(raised, Is.EqualTo(0));
        }

        [Test]
        public void Unsubscribed_Handler_IsNotCalled()
        {
            var hub = LocalizationHub.CreateDefault();
            var raised = 0;
            Action handler = () => raised++;
            hub.LanguageChanged += handler;
            hub.LanguageChanged -= handler;

            hub.SetLanguage("en");

            Assert.That(raised, Is.EqualTo(0));
        }

        [Test]
        public void Constructor_RejectsNullLocalizer()
        {
            Assert.Throws<ArgumentNullException>(() => new LocalizationHub(null));
        }

        [Test]
        public void Languages_ExposesSpanishAndEnglish()
        {
            var hub = new LocalizationHub(Localizer.FromEmbeddedResources());

            Assert.That(hub.Languages, Is.EquivalentTo(new[] { "es", "en" }));
        }
    }
}
