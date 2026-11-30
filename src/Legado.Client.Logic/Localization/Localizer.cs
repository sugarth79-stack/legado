using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Legado.Client.Logic.Localization
{
    /// <summary>Textos localizados por clave. Idioma por defecto del cliente: "es".</summary>
    public sealed class Localizer
    {
        public const string DefaultLanguage = "es";

        private readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> _tables;
        private string _language;

        public Localizer(IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> tables, string language)
        {
            _tables = tables ?? throw new ArgumentNullException(nameof(tables));
            _language = Validate(language);
        }

        public string Language
        {
            get => _language;
            set => _language = Validate(value);
        }

        public IReadOnlyCollection<string> Languages => _tables.Keys.ToArray();

        /// <summary>Claves definidas para un idioma.</summary>
        public IReadOnlyCollection<string> Keys(string language)
        {
            return _tables[Validate(language)].Keys.ToArray();
        }

        /// <summary>Texto de la clave en el idioma actual; "[clave]" si no existe.</summary>
        public string Get(string key)
        {
            if (key == null) return "[]";
            return _tables[_language].TryGetValue(key, out var text) ? text : "[" + key + "]";
        }

        public static Localizer FromEmbeddedResources()
        {
            var tables = new Dictionary<string, IReadOnlyDictionary<string, string>>
            {
                ["es"] = Load("es"),
                ["en"] = Load("en"),
            };
            return new Localizer(tables, DefaultLanguage);
        }

        private static IReadOnlyDictionary<string, string> Load(string language)
        {
            var name = "Legado.Client.Logic.Localization." + language + ".json";
            using var stream = typeof(Localizer).Assembly.GetManifestResourceStream(name)
                ?? throw new InvalidOperationException("Recurso embebido no encontrado: " + name);
            using var reader = new StreamReader(stream, new System.Text.UTF8Encoding(false));
            return JsonStringMapParser.Parse(reader.ReadToEnd());
        }

        private string Validate(string language)
        {
            if (language == null || !_tables.ContainsKey(language))
                throw new ArgumentException("Idioma no disponible: " + language, nameof(language));
            return language;
        }
    }
}
