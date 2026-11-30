using Legado.Client.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace Legado.Client.UI
{
    /// <summary>
    /// Mensajes de error y avisos del combate (error.*, cast.interrupted) en la parte superior
    /// central durante 2 s. Guarda la clave, no el texto, para traducirlo si cambia el idioma
    /// mientras se muestra. Un mensaje nuevo sustituye al anterior.
    /// </summary>
    [DefaultExecutionOrder(20)]
    [DisallowMultipleComponent]
    public sealed class ErrorMessageView : MonoBehaviour
    {
        /// <summary>Segundos que se muestra cada mensaje (plan del cliente Unity, tarea 8).</summary>
        public const double DisplaySeconds = 2.0;

        // Medidas en unidades de la resolución de referencia. Valores técnicos.
        private static readonly Vector2 Position = new Vector2(0f, -160f);
        private static readonly Vector2 Size = new Vector2(900f, 40f);
        private static readonly Color MessageColor = new Color(1f, 0.25f, 0.2f, 1f);

        private LocalizationHub localization;
        private PlayerCombat combat;
        private Text text;
        private string key;
        private double hideAt;

        public void Initialize(LocalizationHub hub, PlayerCombat playerCombat)
        {
            localization = hub;
            combat = playerCombat;

            var rect = (RectTransform)transform;
            HudBuilder.Place(rect, new Vector2(0.5f, 1f), Position, Size);
            text = HudBuilder.CreateText("Text", rect, 24, TextAnchor.MiddleCenter, MessageColor);
            HudBuilder.Stretch(text.rectTransform);
            text.gameObject.AddComponent<Shadow>();

            localization.LanguageChanged += Refresh;
            if (combat != null)
                combat.MessageRaised += Show;
        }

        private void OnDestroy()
        {
            if (localization != null)
                localization.LanguageChanged -= Refresh;
            if (combat != null)
                combat.MessageRaised -= Show;
        }

        /// <summary>Muestra el texto de la clave durante DisplaySeconds a partir de ahora.</summary>
        public void Show(string messageKey)
        {
            key = messageKey;
            hideAt = Time.timeAsDouble + DisplaySeconds;
            Refresh();
        }

        private void Update()
        {
            if (key != null && Time.timeAsDouble >= hideAt)
            {
                key = null;
                Refresh();
            }
        }

        private void Refresh()
        {
            if (text != null)
                text.text = key != null ? localization.Get(key) : string.Empty;
        }
    }
}
