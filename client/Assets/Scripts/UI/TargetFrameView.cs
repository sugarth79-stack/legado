using Legado.Client.Combat;
using Legado.Client.Logic.Hud;
using Legado.Client.Provisional;
using UnityEngine;
using UnityEngine.UI;

namespace Legado.Client.UI
{
    /// <summary>
    /// Marco de objetivo arriba a la izquierda: nombre localizado del objetivo (o "sin objetivo")
    /// y, si es un muñeco de prácticas, su barra de vida con HudFormat.Health.
    /// </summary>
    [DefaultExecutionOrder(20)]
    [DisallowMultipleComponent]
    public sealed class TargetFrameView : MonoBehaviour
    {
        private const string NoTargetKey = "target.none";

        // Medidas en unidades de la resolución de referencia. Valores técnicos.
        private static readonly Vector2 Position = new Vector2(24f, -24f);
        private static readonly Vector2 Size = new Vector2(320f, 76f);

        private static readonly Color BackgroundColor = new Color(0.08f, 0.1f, 0.14f, 0.85f);
        private static readonly Color HealthBackColor = new Color(0.25f, 0.05f, 0.05f, 1f);
        private static readonly Color HealthFillColor = new Color(0.2f, 0.75f, 0.25f, 1f);

        private LocalizationHub localization;
        private TargetingController targeting;
        private Text nameText;
        private GameObject healthBar;
        private RectTransform healthFill;
        private Text healthText;
        private Targetable target;
        private TrainingDummy dummy;
        private int shownHealth = -1;

        public void Initialize(LocalizationHub hub, TargetingController targetingController)
        {
            localization = hub;
            targeting = targetingController;

            var rect = (RectTransform)transform;
            HudBuilder.Place(rect, new Vector2(0f, 1f), Position, Size);
            var background = HudBuilder.CreateImage("Background", rect, BackgroundColor);
            HudBuilder.Stretch(background.rectTransform);

            nameText = HudBuilder.CreateText("Name", rect, 20, TextAnchor.UpperLeft, Color.white);
            HudBuilder.Place(nameText.rectTransform, new Vector2(0f, 1f), new Vector2(10f, -8f), new Vector2(Size.x - 20f, 26f));

            var back = HudBuilder.CreateImage("HealthBar", rect, HealthBackColor);
            HudBuilder.Place(back.rectTransform, new Vector2(0f, 0f), new Vector2(10f, 10f), new Vector2(Size.x - 20f, 24f));
            healthBar = back.gameObject;
            healthFill = HudBuilder.CreateFill("Fill", back.rectTransform, HealthFillColor);
            healthText = HudBuilder.CreateText("Value", back.rectTransform, 16, TextAnchor.MiddleCenter, Color.white);
            HudBuilder.Stretch(healthText.rectTransform);

            localization.LanguageChanged += RefreshName;
            if (targeting != null)
                targeting.TargetChanged += OnTargetChanged;
            OnTargetChanged(targeting != null ? targeting.CurrentTarget : null);
        }

        private void OnDestroy()
        {
            if (localization != null)
                localization.LanguageChanged -= RefreshName;
            if (targeting != null)
                targeting.TargetChanged -= OnTargetChanged;
        }

        private void OnTargetChanged(Targetable newTarget)
        {
            target = newTarget;
            dummy = target != null ? target.GetComponent<TrainingDummy>() : null;
            shownHealth = -1;
            healthBar.SetActive(dummy != null);
            RefreshName();
            RefreshHealth();
        }

        private void Update()
        {
            RefreshHealth();
        }

        private void RefreshName()
        {
            if (nameText == null)
                return;
            nameText.text = localization.Get(target != null ? target.DisplayNameKey : NoTargetKey);
        }

        // Sondea la vida cada fotograma (barato) para no depender del orden de los eventos del muñeco.
        private void RefreshHealth()
        {
            if (dummy == null || healthText == null)
                return;
            var health = dummy.Health;
            if (health.Current == shownHealth)
                return;
            shownHealth = health.Current;
            healthText.text = HudFormat.Health(health.Current, health.Max);
            HudBuilder.SetHorizontalFill(healthFill, (float)health.Current / health.Max);
        }
    }
}
