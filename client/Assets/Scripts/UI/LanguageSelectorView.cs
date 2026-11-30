using UnityEngine;
using UnityEngine.UI;

namespace Legado.Client.UI
{
    /// <summary>
    /// Selector de idioma arriba a la derecha: etiqueta "settings.language" y un botón por idioma
    /// (es, en) con el nombre del idioma de "language.&lt;código&gt;". Al pulsar cambia el idioma de
    /// LocalizationHub, que avisa a todas las vistas para que refresquen sus textos.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LanguageSelectorView : MonoBehaviour
    {
        /// <summary>Idiomas del selector, en orden (spec: español e inglés).</summary>
        public static readonly string[] SelectorLanguages = { "es", "en" };

        private const string TitleKey = "settings.language";
        private const string LanguageKeyPrefix = "language.";

        // Medidas en unidades de la resolución de referencia. Valores técnicos.
        private static readonly Vector2 Position = new Vector2(-24f, -24f);
        private const float ButtonWidth = 120f;
        private const float RowHeight = 34f;
        private const float Spacing = 8f;

        private static readonly Color ButtonColor = new Color(0.12f, 0.15f, 0.2f, 0.9f);
        private static readonly Color SelectedColor = new Color(0.85f, 0.65f, 0.2f, 1f);

        private LocalizationHub localization;
        private Text title;
        private Text[] labels;
        private Image[] backgrounds;

        public void Initialize(LocalizationHub hub)
        {
            localization = hub;

            var count = SelectorLanguages.Length;
            var width = count * ButtonWidth + (count - 1) * Spacing;
            var rect = (RectTransform)transform;
            HudBuilder.Place(rect, new Vector2(1f, 1f), Position, new Vector2(width, RowHeight * 2f + Spacing));

            title = HudBuilder.CreateText("Title", rect, 18, TextAnchor.MiddleRight, Color.white);
            HudBuilder.Place(title.rectTransform, new Vector2(1f, 1f), Vector2.zero, new Vector2(width, RowHeight));

            labels = new Text[count];
            backgrounds = new Image[count];
            for (var i = 0; i < count; i++)
                CreateButton(rect, i, width);

            localization.LanguageChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (localization != null)
                localization.LanguageChanged -= Refresh;
        }

        private void CreateButton(RectTransform parent, int index, float totalWidth)
        {
            var language = SelectorLanguages[index];
            var background = HudBuilder.CreateImage("Language_" + language, parent, ButtonColor);
            background.raycastTarget = true; // recibe el clic
            HudBuilder.Place(background.rectTransform, new Vector2(0f, 0f),
                new Vector2(index * (ButtonWidth + Spacing), 0f), new Vector2(ButtonWidth, RowHeight));

            var button = background.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.onClick.AddListener(() => localization.SetLanguage(language));

            var label = HudBuilder.CreateText("Label", background.rectTransform, 18, TextAnchor.MiddleCenter, Color.white);
            HudBuilder.Stretch(label.rectTransform);

            labels[index] = label;
            backgrounds[index] = background;
        }

        private void Refresh()
        {
            if (labels == null)
                return;
            title.text = localization.Get(TitleKey);
            for (var i = 0; i < labels.Length; i++)
            {
                var language = SelectorLanguages[i];
                labels[i].text = localization.Get(LanguageKeyPrefix + language);
                // Resalta el idioma activo.
                backgrounds[i].color = language == localization.Language ? SelectedColor : ButtonColor;
            }
        }
    }
}
