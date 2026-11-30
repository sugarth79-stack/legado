using Legado.Client.Combat;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Legado.Client.UI
{
    /// <summary>
    /// Construye por código el HUD con uGUI (sin prefabs ni escenas): lienzo en pantalla escalado
    /// a 1920x1080, EventSystem con el módulo de UI del Input System, barra de acciones 1-6, marco
    /// de objetivo, barra de lanzamiento, mensajes de error, números de daño y selector de idioma.
    /// No escribe texto visible: todas las vistas leen sus textos de LocalizationHub por clave.
    /// </summary>
    public static class HudBuilder
    {
        /// <summary>Resolución de referencia del CanvasScaler. Valor técnico.</summary>
        public static readonly Vector2 ReferenceResolution = new Vector2(1920f, 1080f);

        // Fuente integrada de Unity 6 (Arial.ttf ya no existe como recurso integrado).
        private const string BuiltinFontName = "LegacyRuntime.ttf";

        private static Font font;

        /// <summary>Fuente común del HUD.</summary>
        public static Font Font
        {
            get
            {
                if (font == null)
                    font = Resources.GetBuiltinResource<Font>(BuiltinFontName);
                return font;
            }
        }

        /// <summary>Crea el HUD y lo conecta. Devuelve el objeto raíz del lienzo.</summary>
        public static GameObject Build(LocalizationHub localization, PlayerCombat combat,
            TargetingController targeting, Camera worldCamera)
        {
            EnsureEventSystem();

            var canvasObject = new GameObject("Hud", typeof(RectTransform));
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();
            var root = (RectTransform)canvasObject.transform;

            // Los números de daño van primero para quedar por debajo del resto del HUD.
            var damageLayer = CreateRect("FloatingDamage", root);
            Stretch(damageLayer);
            FloatingDamage.Attach(combat, damageLayer, worldCamera);

            CreateRect("ActionBar", root).gameObject.AddComponent<ActionBarView>().Initialize(localization, combat);
            CreateRect("CastBar", root).gameObject.AddComponent<CastBarView>().Initialize(localization, combat);
            CreateRect("TargetFrame", root).gameObject.AddComponent<TargetFrameView>().Initialize(localization, targeting);
            CreateRect("ErrorMessage", root).gameObject.AddComponent<ErrorMessageView>().Initialize(localization, combat);
            CreateRect("LanguageSelector", root).gameObject.AddComponent<LanguageSelectorView>().Initialize(localization);

            return canvasObject;
        }

        // Un único EventSystem: si ya hay uno activo se reutiliza.
        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null)
                return;
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            var module = go.AddComponent<InputSystemUIInputModule>();
            if (module.actionsAsset == null)
                module.AssignDefaultActions();
        }

        // --- Utilidades para que las vistas construyan sus elementos ---

        internal static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        /// <summary>Coloca el rectángulo con un ancla/pivote común, posición y tamaño en unidades de referencia.</summary>
        internal static void Place(RectTransform rect, Vector2 anchorAndPivot, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchorAndPivot;
            rect.anchorMax = anchorAndPivot;
            rect.pivot = anchorAndPivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        /// <summary>Ocupa todo el padre.</summary>
        internal static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        internal static Image CreateImage(string name, Transform parent, Color color)
        {
            var rect = CreateRect(name, parent);
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        /// <summary>Texto vacío; el contenido lo pone la vista desde LocalizationHub o HudFormat.</summary>
        internal static Text CreateText(string name, Transform parent, int fontSize, TextAnchor alignment, Color color)
        {
            var rect = CreateRect(name, parent);
            var text = rect.gameObject.AddComponent<Text>();
            text.font = Font;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            text.text = string.Empty;
            return text;
        }

        /// <summary>Barra de relleno horizontal o vertical: devuelve el rectángulo del relleno, que se ajusta con SetFill.</summary>
        internal static RectTransform CreateFill(string name, Transform parent, Color color)
        {
            var image = CreateImage(name, parent, color);
            var rect = image.rectTransform;
            Stretch(rect);
            return rect;
        }

        /// <summary>Relleno de izquierda a derecha (fracción en [0,1]).</summary>
        internal static void SetHorizontalFill(RectTransform fill, float fraction)
        {
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = new Vector2(Mathf.Clamp01(fraction), 1f);
            fill.offsetMin = Vector2.zero;
            fill.offsetMax = Vector2.zero;
        }

        /// <summary>Relleno de abajo arriba (fracción en [0,1]).</summary>
        internal static void SetVerticalFill(RectTransform fill, float fraction)
        {
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = new Vector2(1f, Mathf.Clamp01(fraction));
            fill.offsetMin = Vector2.zero;
            fill.offsetMax = Vector2.zero;
        }
    }
}
