// PROVISIONAL: no es diseño del juego
using System;
using Legado.Client.Combat;
using Legado.Core.Combat;
using UnityEngine;

namespace Legado.Client.Provisional
{
    /// <summary>
    /// Muñeco de prácticas: objetivo seleccionable con la vida de Legado.Core
    /// (500 de vida, regeneración completa 5 s después del último golpe; a 0 se queda en 0).
    /// Nunca muere: no hay lógica de muerte, solo representación.
    /// </summary>
    [RequireComponent(typeof(Targetable))]
    [DisallowMultipleComponent]
    public sealed class TrainingDummy : MonoBehaviour
    {
        private Health health;
        private int lastReportedHealth = -1;

        /// <summary>Se lanza cuando cambia la vida (golpe o regeneración).</summary>
        public event Action<TrainingDummy> HealthChanged;

        /// <summary>
        /// Vida del muñeco. Se crea de forma perezosa para que también funcione en modo
        /// edición, donde Unity no llama a Awake.
        /// </summary>
        public Health Health
        {
            get
            {
                EnsureSetup();
                return health;
            }
        }

        /// <summary>Aplica daño con el tiempo del juego en segundos (Time.timeAsDouble).</summary>
        public void ApplyDamage(int amount, double now)
        {
            Health.ApplyDamage(amount, now);
            ReportIfChanged();
        }

        private void Awake()
        {
            EnsureSetup();
        }

        private void Update()
        {
            Health.Update(Time.timeAsDouble);
            ReportIfChanged();
        }

        private void EnsureSetup()
        {
            if (health != null)
                return;
            health = new Health(ProvisionalValues.DummyMaxHealth, ProvisionalValues.DummyRegenDelaySeconds);
            lastReportedHealth = health.Current;

            var targetable = GetComponent<Targetable>();
            if (targetable != null && string.IsNullOrEmpty(targetable.Id))
                targetable.Initialize(ProvisionalValues.DummyId, ProvisionalValues.DummyNameKey);
        }

        private void ReportIfChanged()
        {
            if (health.Current == lastReportedHealth)
                return;
            lastReportedHealth = health.Current;
            HealthChanged?.Invoke(this);
        }
    }
}
