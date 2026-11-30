using System.Globalization;
using Legado.Client.Combat;
using Legado.Client.Logic.Hud;
using Legado.Client.Provisional;
using Legado.Core.Combat.Abilities;
using UnityEngine;
using UnityEngine.UI;

namespace Legado.Client.UI
{
    /// <summary>
    /// Barra de acciones 1-6 abajo en el centro. Cada hueco muestra su tecla, el nombre localizado
    /// de la habilidad y, si está en recarga, un velo proporcional y el tiempo restante con
    /// HudFormat.Cooldown. Los huecos 4-6 se dibujan vacíos.
    /// </summary>
    [DefaultExecutionOrder(20)] // después de PlayerCombat
    [DisallowMultipleComponent]
    public sealed class ActionBarView : MonoBehaviour
    {
        // Medidas en unidades de la resolución de referencia (1920x1080). Valores técnicos.
        private const float SlotSize = 84f;
        private const float SlotSpacing = 8f;
        private const float BottomMargin = 24f;

        private static readonly Color SlotColor = new Color(0.08f, 0.1f, 0.14f, 0.85f);
        private static readonly Color EmptySlotColor = new Color(0.08f, 0.1f, 0.14f, 0.45f);
        private static readonly Color CooldownVeilColor = new Color(0f, 0f, 0f, 0.6f);

        private LocalizationHub localization;
        private PlayerCombat combat;
        private Slot[] slots;

        public void Initialize(LocalizationHub hub, PlayerCombat playerCombat)
        {
            localization = hub;
            combat = playerCombat;

            var rect = (RectTransform)transform;
            var count = TestAbilities.ActionBarSlotCount;
            var width = count * SlotSize + (count - 1) * SlotSpacing;
            HudBuilder.Place(rect, new Vector2(0.5f, 0f), new Vector2(0f, BottomMargin), new Vector2(width, SlotSize));

            slots = new Slot[count];
            for (var i = 0; i < count; i++)
                slots[i] = CreateSlot(rect, i);

            localization.LanguageChanged += RefreshNames;
            RefreshNames();
        }

        private void OnDestroy()
        {
            if (localization != null)
                localization.LanguageChanged -= RefreshNames;
        }

        private void Update()
        {
            if (slots == null || combat == null)
                return;
            var now = Time.timeAsDouble;
            for (var i = 0; i < slots.Length; i++)
            {
                var slot = slots[i];
                if (slot.Ability == null)
                    continue;
                var remaining = combat.Cooldowns.Remaining(slot.Ability.Id, now);
                var label = HudFormat.Cooldown(remaining);
                if (!string.Equals(label, slot.CooldownText.text))
                    slot.CooldownText.text = label;
                var fraction = slot.Ability.Cooldown > 0 ? (float)(remaining / slot.Ability.Cooldown) : 0f;
                HudBuilder.SetVerticalFill(slot.CooldownVeil, fraction);
            }
        }

        private void RefreshNames()
        {
            if (slots == null)
                return;
            for (var i = 0; i < slots.Length; i++)
            {
                if (slots[i].Ability != null)
                    slots[i].NameText.text = localization.Get(TestAbilities.NameKey(slots[i].Ability));
            }
        }

        private static Slot CreateSlot(RectTransform bar, int index)
        {
            var ability = TestAbilities.ForSlot(index);
            var background = HudBuilder.CreateImage("Slot" + (index + 1).ToString(CultureInfo.InvariantCulture), bar,
                ability != null ? SlotColor : EmptySlotColor);
            var rect = background.rectTransform;
            HudBuilder.Place(rect, new Vector2(0f, 0.5f), new Vector2(index * (SlotSize + SlotSpacing), 0f),
                new Vector2(SlotSize, SlotSize));

            // La tecla es un número, igual en todos los idiomas.
            var key = HudBuilder.CreateText("Key", rect, 16, TextAnchor.UpperLeft, Color.white);
            HudBuilder.Stretch(key.rectTransform);
            key.rectTransform.offsetMin = new Vector2(6f, 4f);
            key.rectTransform.offsetMax = new Vector2(-6f, -4f);
            key.text = (index + 1).ToString(CultureInfo.InvariantCulture);

            var slot = new Slot { Ability = ability };
            if (ability == null)
                return slot;

            var name = HudBuilder.CreateText("Name", rect, 13, TextAnchor.LowerCenter, Color.white);
            HudBuilder.Stretch(name.rectTransform);
            name.rectTransform.offsetMin = new Vector2(4f, 4f);
            name.rectTransform.offsetMax = new Vector2(-4f, -4f);
            slot.NameText = name;

            slot.CooldownVeil = HudBuilder.CreateFill("CooldownVeil", rect, CooldownVeilColor);
            HudBuilder.SetVerticalFill(slot.CooldownVeil, 0f);

            var cooldown = HudBuilder.CreateText("Cooldown", rect, 28, TextAnchor.MiddleCenter, Color.white);
            HudBuilder.Stretch(cooldown.rectTransform);
            cooldown.fontStyle = FontStyle.Bold;
            slot.CooldownText = cooldown;
            return slot;
        }

        private sealed class Slot
        {
            public AbilityDefinition Ability;
            public Text NameText;
            public Text CooldownText;
            public RectTransform CooldownVeil;
        }
    }
}
