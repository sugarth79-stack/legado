using Legado.Client.Provisional;
using UnityEngine;

namespace Legado.Client.Player
{
    /// <summary>
    /// Mueve el personaje con CharacterController según la intención de PlayerInputReader:
    /// avance/retroceso y lateral a 6 m/s, giro con A/D a 180°/s, salto con gravedad.
    /// Anima idle/walk/jump con el componente Animation (legacy) del modelo si existe.
    /// Solo representa y predice: no decide reglas de juego.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [DisallowMultipleComponent]
    public sealed class PlayerController : MonoBehaviour
    {
        private const string IdleClip = "idle";
        private const string WalkClip = "walk";
        private const string JumpClip = "jump";
        private const float CrossFadeSeconds = 0.15f;

        // Velocidad vertical que mantiene al personaje pegado al suelo. Valor técnico.
        private const float GroundStickSpeed = -2f;

        // Desplazamiento horizontal mínimo (m) para considerar que el personaje se ha movido. Valor técnico.
        private const float MovedEpsilon = 0.0001f;

        private CharacterController controller;
        private PlayerInputReader input;
        private Animation animationComponent;
        private float yawDegrees;
        private float verticalSpeed;
        private string currentClip;

        /// <summary>Se desplazó horizontalmente en este fotograma (para interrumpir lanzamientos).</summary>
        public bool MovedThisFrame { get; private set; }

        public bool IsGrounded => controller != null && controller.isGrounded;

        /// <summary>Conecta la entrada y, opcionalmente, el componente Animation del modelo.</summary>
        public void Initialize(PlayerInputReader reader, Animation modelAnimation)
        {
            input = reader;
            animationComponent = modelAnimation;
            PrepareClips();
            Play(IdleClip);
        }

        /// <summary>Gira el personaje (p. ej. al arrastrar con el botón derecho).</summary>
        public void RotateBy(float degrees)
        {
            yawDegrees = Mathf.Repeat(yawDegrees + degrees, 360f);
            transform.rotation = Quaternion.Euler(0f, yawDegrees, 0f);
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            yawDegrees = transform.eulerAngles.y;
        }

        private void Update()
        {
            MovedThisFrame = false;
            if (input == null)
                return;

            var intent = input.Movement;
            var dt = Time.deltaTime;

            if (intent.Turn != 0.0)
                RotateBy((float)intent.Turn * ProvisionalValues.TurnSpeedDegreesPerSecond * dt);

            var local = new Vector3((float)intent.Strafe, 0f, (float)intent.Forward);
            if (local.sqrMagnitude > 1f)
                local.Normalize();
            var horizontal = transform.TransformDirection(local) * ProvisionalValues.MoveSpeedMetersPerSecond;

            var grounded = controller.isGrounded;
            if (grounded && verticalSpeed < 0f)
                verticalSpeed = GroundStickSpeed;
            if (grounded && intent.Jump)
                verticalSpeed = ProvisionalValues.JumpSpeedMetersPerSecond;
            verticalSpeed += ProvisionalValues.GravityMetersPerSecondSquared * dt;

            var before = transform.position;
            controller.Move((horizontal + Vector3.up * verticalSpeed) * dt);
            var moved = transform.position - before;
            moved.y = 0f;
            MovedThisFrame = moved.sqrMagnitude > MovedEpsilon * MovedEpsilon;

            UpdateAnimation(local.sqrMagnitude > 0f);
        }

        private void UpdateAnimation(bool hasHorizontalInput)
        {
            if (!controller.isGrounded)
                Play(JumpClip);
            else if (hasHorizontalInput)
                Play(WalkClip);
            else
                Play(IdleClip);
        }

        private void PrepareClips()
        {
            if (animationComponent == null)
                return;
            SetWrap(IdleClip, WrapMode.Loop);
            SetWrap(WalkClip, WrapMode.Loop);
            SetWrap(JumpClip, WrapMode.ClampForever);
        }

        private void SetWrap(string clip, WrapMode mode)
        {
            var state = animationComponent[clip];
            if (state != null)
                state.wrapMode = mode;
        }

        // Si el modelo no tiene Animation o le falta el clip, no se anima (sin errores).
        private void Play(string clip)
        {
            if (animationComponent == null || currentClip == clip)
                return;
            if (animationComponent[clip] == null)
                return;
            currentClip = clip;
            animationComponent.CrossFade(clip, CrossFadeSeconds);
        }
    }
}
