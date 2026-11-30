using System.Collections.Generic;
using UnityEngine;

namespace Legado.Client.Combat
{
    /// <summary>
    /// Marca una entidad como seleccionable como objetivo. Guarda un identificador estable
    /// (el que usa TargetSelector) y la clave de localización de su nombre; nunca texto visible.
    /// Necesita un Collider en su jerarquía para poder seleccionarse con clic.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Targetable : MonoBehaviour
    {
        private static readonly List<Targetable> ActiveList = new List<Targetable>();

        [SerializeField] private string id = string.Empty;
        [SerializeField] private string displayNameKey = string.Empty;

        /// <summary>Objetivos activos en la escena (registrados en OnEnable).</summary>
        public static IReadOnlyList<Targetable> Active => ActiveList;

        public string Id => id;

        /// <summary>Clave de localización del nombre visible (p. ej. "target.training_dummy").</summary>
        public string DisplayNameKey => displayNameKey;

        /// <summary>Configura el objetivo cuando se crea por código.</summary>
        public void Initialize(string targetId, string nameKey)
        {
            id = targetId ?? string.Empty;
            displayNameKey = nameKey ?? string.Empty;
        }

        private void OnEnable()
        {
            if (!ActiveList.Contains(this))
                ActiveList.Add(this);
        }

        private void OnDisable()
        {
            ActiveList.Remove(this);
        }

        // Con "Enter Play Mode Options" sin recarga de dominio, el estado estático sobrevive
        // entre sesiones de Play: se vacía al arrancar.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetRegistry()
        {
            ActiveList.Clear();
        }
    }
}
