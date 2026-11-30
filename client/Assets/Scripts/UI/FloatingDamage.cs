using System.Globalization;
using Legado.Client.Combat;
using Legado.Client.Provisional;
using UnityEngine;
using UnityEngine.UI;

namespace Legado.Client.UI
{
    /// <summary>
    /// Número de daño flotante: se proyecta desde el mundo (encima del muñeco) a la pantalla,
    /// sube y se desvanece durante 1 s y se destruye. Solo representa el daño que ya aplicó
    /// PlayerCombat con las reglas de Legado.Core.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FloatingDamage : MonoBehaviour
    {
        // Animación del número. Valores técnicos de presentación.
        private const float LifetimeSeconds = 1f;
        private const float RiseMeters = 1.5f;
        private const float HeadroomMeters = 0.3f;
        private const int FontSize = 32;
        private static readonly Color DamageColor = new Color(1f, 0.85f, 0.2f, 1f);

        private Camera viewCamera;
        private Vector3 origin;
        private Text text;
        private float elapsed;

        /// <summary>Crea un número flotante por cada golpe de PlayerCombat dentro de la capa indicada.</summary>
        public static void Attach(PlayerCombat combat, RectTransform layer, Camera worldCamera)
        {
            if (combat == null)
                return;
            combat.DamageDealt += (dummy, amount) =>
            {
                // La capa o el muñeco pueden haberse destruido (cambio de escena).
                if (layer == null || dummy == null)
                    return;
                Spawn(layer, worldCamera, AbovePosition(dummy), amount);
            };
        }

        /// <summary>Instancia el número sobre la posición del mundo indicada.</summary>
        public static FloatingDamage Spawn(RectTransform layer, Camera worldCamera, Vector3 worldPosition, int amount)
        {
            var label = HudBuilder.CreateText("Damage", layer, FontSize, TextAnchor.MiddleCenter, DamageColor);
            label.fontStyle = FontStyle.Bold;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.rectTransform.sizeDelta = new Vector2(160f, 48f);
            label.text = amount.ToString(CultureInfo.InvariantCulture);
            label.gameObject.AddComponent<Outline>();

            var floating = label.gameObject.AddComponent<FloatingDamage>();
            floating.viewCamera = worldCamera;
            floating.origin = worldPosition;
            floating.text = label;
            floating.Place(0f);
            return floating;
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            if (elapsed >= LifetimeSeconds)
            {
                Destroy(gameObject);
                return;
            }
            Place(elapsed / LifetimeSeconds);
        }

        // t en [0,1]: sube RiseMeters y la opacidad baja de 1 a 0.
        private void Place(float t)
        {
            var cam = viewCamera != null ? viewCamera : Camera.main;
            if (cam == null)
            {
                text.enabled = false;
                return;
            }
            var screen = cam.WorldToScreenPoint(origin + Vector3.up * (RiseMeters * t));
            // Detrás de la cámara no se dibuja.
            text.enabled = screen.z > 0f;
            // En un lienzo ScreenSpaceOverlay la posición del mundo del RectTransform son píxeles de pantalla.
            text.rectTransform.position = new Vector3(screen.x, screen.y, 0f);
            var color = DamageColor;
            color.a = 1f - t;
            text.color = color;
        }

        // Justo por encima del colisionador del muñeco (o de su origen si no tiene).
        private static Vector3 AbovePosition(TrainingDummy dummy)
        {
            var collider = dummy.GetComponentInChildren<Collider>();
            if (collider != null)
            {
                var bounds = collider.bounds;
                return new Vector3(bounds.center.x, bounds.max.y + HeadroomMeters, bounds.center.z);
            }
            return dummy.transform.position + Vector3.up * HeadroomMeters;
        }
    }
}
