using Legado.Client.Logic.Input;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Legado.Client.Player
{
    /// <summary>
    /// Lee teclado y ratón con el Input System (acciones creadas en código, sin .inputactions)
    /// y publica el estado del fotograma: intención de movimiento (vía MovementMapper), botones
    /// del ratón, arrastre, rueda, clics sin arrastre, Tab, Esc y teclas 1-6 de la barra de acciones.
    /// Se ejecuta antes que el resto de componentes para que todos lean el mismo estado en el fotograma.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        /// <summary>Píxeles de desplazamiento acumulado a partir de los que un clic pasa a ser arrastre. Valor técnico.</summary>
        public const float DragThresholdPixels = 5f;

        private InputAction forward;
        private InputAction backward;
        private InputAction turnLeft;
        private InputAction turnRight;
        private InputAction strafeLeft;
        private InputAction strafeRight;
        private InputAction jump;
        private InputAction leftButton;
        private InputAction rightButton;
        private InputAction look;
        private InputAction scroll;
        private InputAction pointer;
        private InputAction nextTarget;
        private InputAction clearTarget;
        private InputAction[] actionSlots;
        private InputAction[] all;

        private readonly ButtonDrag left = new ButtonDrag();
        private readonly ButtonDrag right = new ButtonDrag();
        private bool cursorLocked;

        /// <summary>Intención de movimiento del fotograma (Jump solo en el fotograma en que se pulsa espacio).</summary>
        public MovementIntent Movement { get; private set; }

        /// <summary>Botón izquierdo mantenido (pulsado fuera de la interfaz).</summary>
        public bool LeftHeld => left.Held;

        /// <summary>Botón derecho mantenido (pulsado fuera de la interfaz).</summary>
        public bool RightHeld => right.Held;

        /// <summary>Desplazamiento del ratón en píxeles en este fotograma.</summary>
        public Vector2 LookDelta { get; private set; }

        /// <summary>Pasos de rueda en este fotograma: positivo hacia arriba, negativo hacia abajo, 0 sin rueda.</summary>
        public float ScrollSteps { get; private set; }

        /// <summary>Posición del puntero en píxeles de pantalla.</summary>
        public Vector2 PointerPosition { get; private set; }

        /// <summary>Se soltó el botón izquierdo en este fotograma sin haber arrastrado.</summary>
        public bool LeftClickedWithoutDrag { get; private set; }

        /// <summary>Tab pulsado en este fotograma.</summary>
        public bool NextTargetPressed { get; private set; }

        /// <summary>Esc pulsado en este fotograma.</summary>
        public bool ClearTargetPressed { get; private set; }

        /// <summary>Hueco de la barra de acciones pulsado en este fotograma (0 = tecla 1 ... 5 = tecla 6) o -1.</summary>
        public int ActionSlotPressed { get; private set; } = -1;

        private void Awake()
        {
            forward = Button("Forward", "<Keyboard>/w");
            backward = Button("Backward", "<Keyboard>/s");
            turnLeft = Button("TurnLeft", "<Keyboard>/a");
            turnRight = Button("TurnRight", "<Keyboard>/d");
            strafeLeft = Button("StrafeLeft", "<Keyboard>/q");
            strafeRight = Button("StrafeRight", "<Keyboard>/e");
            jump = Button("Jump", "<Keyboard>/space");
            leftButton = Button("LeftButton", "<Mouse>/leftButton");
            rightButton = Button("RightButton", "<Mouse>/rightButton");
            look = new InputAction("Look", InputActionType.Value, "<Mouse>/delta", expectedControlType: "Vector2");
            scroll = new InputAction("Scroll", InputActionType.Value, "<Mouse>/scroll", expectedControlType: "Vector2");
            pointer = new InputAction("Pointer", InputActionType.Value, "<Mouse>/position", expectedControlType: "Vector2");
            nextTarget = Button("NextTarget", "<Keyboard>/tab");
            clearTarget = Button("ClearTarget", "<Keyboard>/escape");
            actionSlots = new[]
            {
                Button("ActionSlot1", "<Keyboard>/1"), Button("ActionSlot2", "<Keyboard>/2"),
                Button("ActionSlot3", "<Keyboard>/3"), Button("ActionSlot4", "<Keyboard>/4"),
                Button("ActionSlot5", "<Keyboard>/5"), Button("ActionSlot6", "<Keyboard>/6"),
            };

            var fixedActions = new[]
            {
                forward, backward, turnLeft, turnRight, strafeLeft, strafeRight, jump,
                leftButton, rightButton, look, scroll, pointer, nextTarget, clearTarget,
            };
            all = new InputAction[fixedActions.Length + actionSlots.Length];
            fixedActions.CopyTo(all, 0);
            actionSlots.CopyTo(all, fixedActions.Length);
        }

        private void OnEnable()
        {
            foreach (var action in all)
                action.Enable();
        }

        private void OnDisable()
        {
            foreach (var action in all)
                action.Disable();
            left.Reset();
            right.Reset();
            SetCursorLocked(false);
        }

        private void OnDestroy()
        {
            foreach (var action in all)
                action.Dispose();
        }

        private void Update()
        {
            LookDelta = look.ReadValue<Vector2>();
            PointerPosition = pointer.ReadValue<Vector2>();

            var overUi = IsPointerOverUi();
            left.Update(leftButton, overUi, LookDelta);
            right.Update(rightButton, overUi, LookDelta);
            LeftClickedWithoutDrag = left.ClickedWithoutDrag;

            var wheel = scroll.ReadValue<Vector2>().y;
            ScrollSteps = overUi || Mathf.Approximately(wheel, 0f) ? 0f : Mathf.Sign(wheel);

            NextTargetPressed = nextTarget.WasPressedThisFrame();
            ClearTargetPressed = clearTarget.WasPressedThisFrame();

            // Si se pulsan varias teclas en el mismo fotograma, gana la de número más bajo.
            ActionSlotPressed = -1;
            for (var i = 0; i < actionSlots.Length; i++)
            {
                if (actionSlots[i].WasPressedThisFrame())
                {
                    ActionSlotPressed = i;
                    break;
                }
            }

            Movement = MovementMapper.Map(
                forward.IsPressed(), backward.IsPressed(),
                turnLeft.IsPressed(), turnRight.IsPressed(),
                strafeLeft.IsPressed(), strafeRight.IsPressed(),
                jump.WasPressedThisFrame(),
                left.Held, right.Held);

            // Estilo WoW: mientras se arrastra, el cursor se oculta y se bloquea.
            SetCursorLocked(left.Dragging || right.Dragging);
        }

        private static InputAction Button(string name, string binding)
        {
            return new InputAction(name, InputActionType.Button, binding);
        }

        private static bool IsPointerOverUi()
        {
            var eventSystem = EventSystem.current;
            return eventSystem != null && eventSystem.IsPointerOverGameObject();
        }

        private void SetCursorLocked(bool locked)
        {
            if (cursorLocked == locked)
                return;
            cursorLocked = locked;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        /// <summary>Estado de un botón del ratón: mantenido, arrastrando y clic sin arrastre.</summary>
        private sealed class ButtonDrag
        {
            private float travelled;

            public bool Held { get; private set; }
            public bool Dragging { get; private set; }
            public bool ClickedWithoutDrag { get; private set; }

            public void Update(InputAction button, bool pointerOverUi, Vector2 delta)
            {
                ClickedWithoutDrag = false;

                // Las pulsaciones que empiezan sobre la interfaz no mueven la cámara ni seleccionan.
                if (button.WasPressedThisFrame() && !pointerOverUi)
                {
                    Held = true;
                    Dragging = false;
                    travelled = 0f;
                }

                if (!Held)
                    return;

                if (!button.IsPressed())
                {
                    ClickedWithoutDrag = !Dragging;
                    Held = false;
                    Dragging = false;
                    return;
                }

                // Se acumula el desplazamiento (no la posición) porque con el cursor bloqueado la posición no cambia.
                travelled += delta.magnitude;
                if (travelled >= DragThresholdPixels)
                    Dragging = true;
            }

            public void Reset()
            {
                Held = false;
                Dragging = false;
                ClickedWithoutDrag = false;
                travelled = 0f;
            }
        }
    }
}
