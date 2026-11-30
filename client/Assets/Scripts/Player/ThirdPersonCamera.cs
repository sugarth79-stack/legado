using Legado.Client.Combat;
using Legado.Client.Logic.Camera;
using UnityEngine;

namespace Legado.Client.Player
{
    /// <summary>
    /// Cámara en tercera persona estilo WoW sobre OrbitCamera (Legado.Client.Logic).
    /// La guiñada de la órbita es relativa a la orientación del personaje, así que la cámara
    /// le sigue al girar con A/D. Arrastre izquierdo: solo cámara. Arrastre derecho: el
    /// personaje se orienta hacia donde mira la cámara y ambos giran juntos. Rueda: zoom.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        /// <summary>Grados de giro por píxel de ratón. Valor técnico.</summary>
        public const float DegreesPerPixel = 0.25f;

        /// <summary>Metros de zoom por paso de rueda. Valor técnico.</summary>
        public const float ZoomStepMeters = 1f;

        // Separación (m) que se deja entre la cámara y lo que la tapa. Valor técnico.
        private const float CollisionPadding = 0.2f;

        // Distancia mínima (m) al punto de mira aunque algo tape la cámara. Valor técnico.
        private const float MinClampedDistance = 0.3f;

        private readonly OrbitCamera orbit = new OrbitCamera();
        private readonly RaycastHit[] hits = new RaycastHit[16];

        private Transform target;
        private PlayerController player;
        private PlayerInputReader input;
        private float pivotHeight = 1.5f;

        public OrbitCamera Orbit => orbit;

        /// <summary>Conecta la cámara con el personaje. <paramref name="pivotHeightMeters"/>: altura del punto al que mira.</summary>
        public void Initialize(Transform followTarget, PlayerController playerController, PlayerInputReader reader,
            float pivotHeightMeters)
        {
            target = followTarget;
            player = playerController;
            input = reader;
            pivotHeight = pivotHeightMeters;
            LateUpdate();
        }

        // En Update (antes que PlayerController) para que el giro del personaje afecte ya a su movimiento.
        private void Update()
        {
            if (input == null)
                return;

            var dx = input.LookDelta.x * DegreesPerPixel;
            var dy = input.LookDelta.y * DegreesPerPixel;

            if (input.RightHeld)
            {
                // El personaje pasa a mirar hacia donde mira la cámara y luego gira con el ratón.
                if (player != null && orbit.Yaw != 0.0)
                {
                    player.RotateBy((float)orbit.Yaw);
                    orbit.Rotate(-orbit.Yaw, 0.0);
                }
                if (player != null)
                    player.RotateBy(dx);
                // Ratón hacia arriba = mirar hacia arriba = bajar la cámara (cabeceo menor).
                orbit.Rotate(0.0, -dy);
            }
            else if (input.LeftHeld)
            {
                orbit.Rotate(dx, -dy);
            }

            if (input.ScrollSteps != 0f)
                orbit.Zoom(-input.ScrollSteps * ZoomStepMeters);
        }

        private void LateUpdate()
        {
            if (target == null)
                return;

            var pivot = target.position + Vector3.up * pivotHeight;
            var (x, y, z) = orbit.OffsetFromTarget();
            var offset = Quaternion.Euler(0f, target.eulerAngles.y, 0f) * new Vector3((float)x, (float)y, (float)z);
            var distance = offset.magnitude;
            if (distance <= Mathf.Epsilon)
                return;
            var direction = offset / distance;

            distance = ClampToObstacles(pivot, direction, distance);
            transform.position = pivot + direction * distance;
            transform.rotation = Quaternion.LookRotation(pivot - transform.position, Vector3.up);
        }

        // Acerca la cámara si el escenario la tapa; ignora al propio personaje y a los objetivos.
        private float ClampToObstacles(Vector3 pivot, Vector3 direction, float distance)
        {
            var count = Physics.RaycastNonAlloc(pivot, direction, hits, distance, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            var closest = distance;
            for (var i = 0; i < count; i++)
            {
                var hitCollider = hits[i].collider;
                if (hitCollider.transform.IsChildOf(target) || hitCollider.GetComponentInParent<Targetable>() != null)
                    continue;
                closest = Mathf.Min(closest, Mathf.Max(MinClampedDistance, hits[i].distance - CollisionPadding));
            }
            return closest;
        }
    }
}
