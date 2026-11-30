using System;
using Legado.Client.Player;
using Legado.Client.Provisional;
using Legado.Core.Combat.Abilities;
using UnityEngine;

namespace Legado.Client.Combat
{
    /// <summary>
    /// Combate de prueba del personaje. Las reglas son de Legado.Core (CastController y
    /// CooldownTracker); este componente solo conecta la entrada, el objetivo y la representación:
    /// teclas 1-3 → TryUse con el objetivo y la distancia actuales; teclas 4-6 son huecos vacíos;
    /// NotifyMoved cuando el personaje se desplaza; al completarse, daño al muñeco de prácticas.
    /// Los mensajes se publican como claves de localización, nunca como texto.
    /// </summary>
    /// <remarks>
    /// Decisión técnica: un lanzamiento con tiempo se resuelve sobre el objetivo que había al
    /// empezarlo, aunque después se cambie o se quite el objetivo. CastController no vuelve a
    /// comprobar el alcance al terminar, así que aquí tampoco.
    /// </remarks>
    [DefaultExecutionOrder(10)] // después de la entrada, el movimiento y la selección de objetivo
    [DisallowMultipleComponent]
    public sealed class PlayerCombat : MonoBehaviour
    {
        /// <summary>Clave del aviso de lanzamiento interrumpido por movimiento.</summary>
        public const string CastInterruptedKey = "cast.interrupted";

        private readonly CastController cast = new CastController();
        private readonly CooldownTracker cooldowns = new CooldownTracker();

        private PlayerController mover;
        private PlayerInputReader input;
        private TargetingController targeting;
        private Targetable castTarget;

        /// <summary>Error o aviso para el jugador; el argumento es una clave de localización.</summary>
        public event Action<string> MessageRaised;

        /// <summary>Se aplicó daño a un muñeco de prácticas (para el número flotante).</summary>
        public event Action<TrainingDummy, int> DamageDealt;

        public CooldownTracker Cooldowns => cooldowns;

        /// <summary>Habilidad que se está lanzando o null.</summary>
        public AbilityDefinition CurrentCast => cast.Current;

        /// <summary>Progreso del lanzamiento actual en [0,1].</summary>
        public double CastProgress(double now)
        {
            return cast.Progress(now);
        }

        public void Initialize(PlayerController playerController, PlayerInputReader reader, TargetingController targetingController)
        {
            mover = playerController;
            input = reader;
            targeting = targetingController;
        }

        /// <summary>Clave de localización del error de un intento fallido; null si el intento tuvo éxito.</summary>
        public static string ErrorKey(AbilityUseResult result)
        {
            switch (result)
            {
                case AbilityUseResult.OnCooldown: return "error.on_cooldown";
                case AbilityUseResult.NoTarget: return "error.no_target";
                case AbilityUseResult.OutOfRange: return "error.out_of_range";
                case AbilityUseResult.AlreadyCasting: return "error.already_casting";
                default: return null;
            }
        }

        /// <summary>
        /// Distancia en el plano XZ (decisión técnica: la misma geometría que la selección con Tab;
        /// la altura del centro del muñeco no cuenta para el alcance).
        /// </summary>
        public static double HorizontalDistance(Vector3 from, Vector3 to)
        {
            double dx = to.x - from.x;
            double dz = to.z - from.z;
            return Math.Sqrt(dx * dx + dz * dz);
        }

        /// <summary>Usa la habilidad del hueco (0 = tecla 1). Los huecos vacíos no hacen nada.</summary>
        public void UseSlot(int slot, double now)
        {
            var ability = TestAbilities.ForSlot(slot);
            if (ability == null)
                return;

            var target = targeting != null ? targeting.CurrentTarget : null;
            var hasTarget = target != null;
            var distance = hasTarget ? HorizontalDistance(transform.position, target.transform.position) : 0.0;

            var result = cast.TryUse(ability, hasTarget, distance, now, cooldowns);
            switch (result)
            {
                case AbilityUseResult.Completed:
                    Resolve(ability, target, now);
                    break;
                case AbilityUseResult.Started:
                    castTarget = target;
                    break;
                default:
                    Raise(ErrorKey(result));
                    break;
            }
        }

        private void Update()
        {
            var now = Time.timeAsDouble;

            if (mover != null && mover.MovedThisFrame && cast.Current != null)
            {
                cast.NotifyMoved(now);
                if (cast.Current == null && cast.LastCastInterrupted)
                {
                    castTarget = null;
                    Raise(CastInterruptedKey);
                }
            }

            var finished = cast.Update(now);
            if (finished != null)
            {
                var target = castTarget;
                castTarget = null;
                Resolve(finished, target, now);
            }

            if (input != null && input.ActionSlotPressed >= 0)
                UseSlot(input.ActionSlotPressed, now);
        }

        // Aplica el daño si el objetivo sigue existiendo y es un muñeco de prácticas.
        private void Resolve(AbilityDefinition ability, Targetable target, double now)
        {
            if (target == null)
                return;
            var dummy = target.GetComponent<TrainingDummy>();
            if (dummy == null)
                return;
            dummy.ApplyDamage(ability.Damage, now);
            DamageDealt?.Invoke(dummy, ability.Damage);
        }

        private void Raise(string key)
        {
            if (key != null)
                MessageRaised?.Invoke(key);
        }
    }
}
