using Legado.Client.Combat;
using Legado.Client.Provisional;
using Legado.Core.Combat.Abilities;
using UnityEngine;
using UnityEngine.UI;

namespace Legado.Client.UI
{
    /// <summary>
    /// Barra de lanzamiento sobre la barra de acciones: visible solo mientras PlayerCombat lanza una
    /// habilidad con tiempo; muestra su nombre localizado y el progreso de CastController.
    /// </summary>
    [DefaultExecutionOrder(20)] // después de PlayerCombat
    [DisallowMultipleComponent]
    public sealed class CastBarView : MonoBehaviour
    {
        // Medidas en unidades de la resolución de referencia. Valores técnicos.
        private static readonly Vector2 Size = new Vector2(360f, 26f);
        private const float BottomOffset = 140f;

        private static readonly Color BackgroundColor = new Color(0.05f, 0.05f, 0.08f, 0.85f);
        private static readonly Color FillColor = new Color(0.95f, 0.75f, 0.25f, 1f);

        private LocalizationHub localization;
        private PlayerCombat combat;
        private GameObject frame;
        private RectTransform fill;
        private Text label;
        private AbilityDefinition shown;

        public void Initialize(LocalizationHub hub, PlayerCombat playerCombat)
        {
            localization = hub;
            combat = playerCombat;

            var rect = (RectTransform)transform;
            HudBuilder.Place(rect, new Vector2(0.5f, 0f), new Vector2(0f, BottomOffset), Size);

            var background = HudBuilder.CreateImage("Background", rect, BackgroundColor);
            HudBuilder.Stretch(background.rectTransform);
            frame = background.gameObject;
            fill = HudBuilder.CreateFill("Fill", background.rectTransform, FillColor);
            HudBuilder.SetHorizontalFill(fill, 0f);
            label = HudBuilder.CreateText("Label", background.rectTransform, 16, TextAnchor.MiddleCenter, Color.white);
            HudBuilder.Stretch(label.rectTransform);
            label.gameObject.AddComponent<Outline>(); // legible sobre el fondo y sobre el relleno
            frame.SetActive(false);

            localization.LanguageChanged += RefreshLabel;
        }

        private void OnDestroy()
        {
            if (localization != null)
                localization.LanguageChanged -= RefreshLabel;
        }

        private void Update()
        {
            if (combat == null || frame == null)
                return;
            var current = combat.CurrentCast;
            if (!ReferenceEquals(current, shown))
            {
                shown = current;
                frame.SetActive(current != null);
                RefreshLabel();
            }
            if (current != null)
                HudBuilder.SetHorizontalFill(fill, (float)combat.CastProgress(Time.timeAsDouble));
        }

        private void RefreshLabel()
        {
            if (label != null)
                label.text = shown != null ? localization.Get(TestAbilities.NameKey(shown)) : string.Empty;
        }
    }
}
