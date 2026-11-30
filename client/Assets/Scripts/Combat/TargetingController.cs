using System;
using System.Collections.Generic;
using Legado.Client.Player;
using Legado.Client.Provisional;
using Legado.Core.Combat;
using Legado.Core.Combat.Targeting;
using UnityEngine;

namespace Legado.Client.Combat
{
    /// <summary>
    /// Selección de objetivo: Tab recorre los Targetable con TargetSelector (Legado.Core;
    /// 40 m y cono de 90° delante del personaje), clic izquierdo sin arrastre sobre un
    /// Targetable lo selecciona y Esc deselecciona. Avisa a la interfaz con TargetChanged.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TargetingController : MonoBehaviour
    {
        private readonly List<TargetCandidate> candidates = new List<TargetCandidate>();
        private readonly RaycastHit[] hits = new RaycastHit[16];

        private Transform player;
        private PlayerInputReader input;
        private Camera viewCamera;

        /// <summary>Objetivo actual o null.</summary>
        public Targetable CurrentTarget { get; private set; }

        /// <summary>Se lanza al cambiar de objetivo; el argumento es null al deseleccionar.</summary>
        public event Action<Targetable> TargetChanged;

        public void Initialize(Transform playerTransform, PlayerInputReader reader, Camera cameraForClicks)
        {
            player = playerTransform;
            input = reader;
            viewCamera = cameraForClicks;
        }

        /// <summary>Fija el objetivo (null para deseleccionar) y avisa si cambia.</summary>
        public void SetTarget(Targetable target)
        {
            if (target == null)
                target = null; // normaliza objetos de Unity destruidos a null real
            if (ReferenceEquals(CurrentTarget, target))
                return;
            CurrentTarget = target;
            TargetChanged?.Invoke(target);
        }

        /// <summary>Selecciona el siguiente objetivo según TargetSelector (lo que hace Tab).</summary>
        public void SelectNext()
        {
            if (player == null)
                return;

            candidates.Clear();
            var active = Targetable.Active;
            for (var i = 0; i < active.Count; i++)
            {
                var t = active[i];
                if (t == null || string.IsNullOrEmpty(t.Id))
                    continue;
                var p = t.transform.position;
                candidates.Add(new TargetCandidate(t.Id, new Vec2(p.x, p.z)));
            }

            var origin = new Vec2(player.position.x, player.position.z);
            var fwd = player.forward;
            var forward = new Vec2(fwd.x, fwd.z);
            if (fwd.x == 0f && fwd.z == 0f)
                return; // sin dirección horizontal no hay cono

            var currentId = CurrentTarget != null ? CurrentTarget.Id : null;
            var nextId = TargetSelector.Next(origin, forward, candidates, currentId,
                ProvisionalValues.TargetingMaxRangeMeters, ProvisionalValues.TargetingConeDegrees);
            if (nextId != null)
                SetTarget(FindById(nextId));
        }

        private void Update()
        {
            // Un objetivo destruido o desactivado deja de estar seleccionado.
            if (!ReferenceEquals(CurrentTarget, null) && (CurrentTarget == null || !CurrentTarget.isActiveAndEnabled))
                SetTarget(null);

            if (input == null)
                return;

            if (input.ClearTargetPressed)
                SetTarget(null);
            else if (input.NextTargetPressed)
                SelectNext();
            else if (input.LeftClickedWithoutDrag)
                SelectUnderPointer();
        }

        // Clic sobre nada no cambia el objetivo (el spec solo define seleccionar y Esc).
        private void SelectUnderPointer()
        {
            if (viewCamera == null)
                return;

            var ray = viewCamera.ScreenPointToRay(input.PointerPosition);
            var count = Physics.RaycastNonAlloc(ray, hits, Mathf.Infinity, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);

            Collider nearest = null;
            var nearestDistance = float.PositiveInfinity;
            for (var i = 0; i < count; i++)
            {
                var hitCollider = hits[i].collider;
                if (player != null && hitCollider.transform.IsChildOf(player))
                    continue; // el propio personaje no tapa el clic
                if (hits[i].distance < nearestDistance)
                {
                    nearestDistance = hits[i].distance;
                    nearest = hitCollider;
                }
            }

            if (nearest == null)
                return;
            var targetable = nearest.GetComponentInParent<Targetable>();
            if (targetable != null)
                SetTarget(targetable);
        }

        private static Targetable FindById(string id)
        {
            var active = Targetable.Active;
            for (var i = 0; i < active.Count; i++)
            {
                if (active[i] != null && string.Equals(active[i].Id, id, StringComparison.Ordinal))
                    return active[i];
            }
            return null;
        }
    }
}
