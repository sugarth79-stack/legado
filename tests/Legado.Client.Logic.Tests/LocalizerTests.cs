using System.Collections.Generic;
using Legado.Client.Logic.Localization;

namespace Legado.Client.Logic.Tests
{
    public class LocalizerTests
    {
        private static Localizer Make(string lang)
        {
            var tables = new Dictionary<string, IReadOnlyDictionary<string, string>>
            {
                ["es"] = new Dictionary<string, string> { ["k"] = "hola" },
                ["en"] = new Dictionary<string, string> { ["k"] = "hello" },
            };
            return new Localizer(tables, lang);
        }

        [Fact]
        public void Gets_text_in_current_language_and_switches()
        {
            var l = Make("es");
            Assert.Equal("hola", l.Get("k"));
            l.Language = "en";
            Assert.Equal("hello", l.Get("k"));
        }

        [Fact]
        public void Null_key_returns_empty_brackets_without_throwing()
        {
            Assert.Equal("[]", Make("es").Get(null));
        }

        [Fact]
        public void Missing_key_is_returned_in_brackets()
        {
            Assert.Equal("[nope]", Make("es").Get("nope"));
        }

        [Fact]
        public void Unknown_language_throws()
        {
            Assert.Throws<System.ArgumentException>(() => Make("fr"));
            var l = Make("es");
            Assert.Throws<System.ArgumentException>(() => { l.Language = "fr"; });
            Assert.Equal("es", l.Language);
        }

        [Fact]
        public void Lists_languages()
        {
            var l = Make("es");
            Assert.Equal(2, l.Languages.Count);
            Assert.Contains("es", l.Languages);
            Assert.Contains("en", l.Languages);
        }

        [Fact]
        public void Embedded_resources_default_to_spanish()
        {
            var l = Localizer.FromEmbeddedResources();
            Assert.Equal("es", l.Language);
            Assert.Equal("Ataque básico", l.Get("ability.test_basic_attack.name"));
            l.Language = "en";
            Assert.Equal("Basic attack", l.Get("ability.test_basic_attack.name"));
        }

        [Fact]
        public void Embedded_resources_have_same_keys_and_all_required_keys()
        {
            var es = Localizer.FromEmbeddedResources();
            var required = new[]
            {
                "ability.test_basic_attack.name", "ability.test_heavy_strike.name", "ability.test_shot.name",
                "target.none", "target.training_dummy", "cast.interrupted", "error.on_cooldown",
                "error.no_target", "error.out_of_range", "error.already_casting",
                "settings.language", "language.es", "language.en",
            };
            var keysEs = new HashSet<string>(es.Keys("es"));
            var keysEn = new HashSet<string>(es.Keys("en"));
            Assert.True(keysEs.SetEquals(keysEn), "es.json y en.json deben tener las mismas claves");
            foreach (var k in required)
            {
                Assert.Contains(k, keysEs);
            }
            foreach (var lang in new[] { "es", "en" })
            {
                es.Language = lang;
                foreach (var k in keysEs)
                {
                    Assert.False(string.IsNullOrWhiteSpace(es.Get(k)), lang + ":" + k);
                }
            }
        }
    }

    public class JsonStringMapParserTests
    {
        [Fact]
        public void Parses_flat_object_with_escapes_and_whitespace()
        {
            var d = JsonStringMapParser.Parse(" {\n \"a\" : \"x\\\"y\\\\z\\n\\t\" ,\"b\":\"\\u00e1\\u00F1\" , \"c\" : \"\" } ");
            Assert.Equal(3, d.Count);
            Assert.Equal("x\"y\\z\n\t", d["a"]);
            Assert.Equal("áñ", d["b"]);
            Assert.Equal("", d["c"]);
        }

        [Fact]
        public void Parses_empty_object()
        {
            Assert.Empty(JsonStringMapParser.Parse("{}"));
        }

        [Theory]
        [InlineData("")]
        [InlineData("[]")]
        [InlineData("{\"a\":1}")]
        [InlineData("{\"a\":{\"b\":\"c\"}}")]
        [InlineData("{\"a\":\"b\",}")]
        [InlineData("{\"a\":\"b\" \"c\":\"d\"}")]
        [InlineData("{\"a\":\"b\"")]
        [InlineData("{\"a\":\"unterminated}")]
        [InlineData("{\"a\":\"b\"} x")]
        [InlineData("{\"a\":\"\\q\"}")]
        [InlineData("{\"a\":\"\\u12\"}")]
        [InlineData("{\"a\":\"b\",\"a\":\"c\"}")]
        [InlineData("{a:\"b\"}")]
        public void Rejects_invalid(string json)
        {
            Assert.Throws<System.FormatException>(() => JsonStringMapParser.Parse(json));
        }
    }
}
