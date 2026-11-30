using System;
using System.Collections.Generic;
using Legado.Client.Logic.Localization;

namespace Legado.Client.UI
{
    /// <summary>
    /// Punto único de localización de la interfaz: comparte un Localizer (Legado.Client.Logic) entre
    /// todas las vistas y avisa con LanguageChanged cuando cambia el idioma para que refresquen sus
    /// textos. Lo crea WorldBootstrap y se pasa a las vistas; no es estado global.
    /// </summary>
    public sealed class LocalizationHub
    {
        private readonly Localizer localizer;

        public LocalizationHub(Localizer localizer)
        {
            this.localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
        }

        /// <summary>Se lanza después de cambiar de idioma (no si se elige el idioma actual).</summary>
        public event Action LanguageChanged;

        public string Language => localizer.Language;

        public IReadOnlyCollection<string> Languages => localizer.Languages;

        /// <summary>Hub con los textos embebidos (es.json/en.json) en el idioma por defecto (español).</summary>
        public static LocalizationHub CreateDefault()
        {
            return new LocalizationHub(Localizer.FromEmbeddedResources());
        }

        /// <summary>Texto de la clave en el idioma actual ("[clave]" si no existe).</summary>
        public string Get(string key)
        {
            return localizer.Get(key);
        }

        /// <summary>Cambia el idioma y avisa a las vistas. Un idioma no disponible lanza ArgumentException.</summary>
        public void SetLanguage(string language)
        {
            if (string.Equals(language, localizer.Language, StringComparison.Ordinal))
                return;
            localizer.Language = language; // valida y lanza si no existe, antes de avisar
            LanguageChanged?.Invoke();
        }
    }
}
