using Legado.Client.Combat;
using Legado.Client.Provisional;
using NUnit.Framework;
using UnityEngine;

namespace Legado.Client.Tests.EditMode
{
    /// <summary>Construcción del muñeco de prácticas sin escena (en modo edición no se llama a Awake).</summary>
    public sealed class TrainingDummyTests
    {
        private GameObject go;
        private TrainingDummy dummy;

        [SetUp]
        public void SetUp()
        {
            go = new GameObject("TrainingDummyTest");
            dummy = go.AddComponent<TrainingDummy>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(go);
        }

        [Test]
        public void StartsWithProvisionalHealth()
        {
            Assert.That(dummy.Health.Max, Is.EqualTo(500));
            Assert.That(dummy.Health.Current, Is.EqualTo(500));
        }

        [Test]
        public void AddsTargetable_WithDummyIdAndNameKey()
        {
            _ = dummy.Health; // fuerza la inicialización perezosa
            var targetable = go.GetComponent<Targetable>();

            Assert.That(targetable, Is.Not.Null);
            Assert.That(targetable.Id, Is.EqualTo("training_dummy"));
            Assert.That(targetable.DisplayNameKey, Is.EqualTo("target.training_dummy"));
        }

        [Test]
        public void ApplyDamage_ReducesHealth_AndRaisesHealthChanged()
        {
            var raised = 0;
            dummy.HealthChanged += _ => raised++;

            dummy.ApplyDamage(20, 10.0);

            Assert.That(dummy.Health.Current, Is.EqualTo(480));
            Assert.That(raised, Is.EqualTo(1));
        }

        [Test]
        public void NeverGoesBelowZero_AndRegeneratesFiveSecondsAfterLastHit()
        {
            dummy.ApplyDamage(10000, 1.0);
            Assert.That(dummy.Health.Current, Is.EqualTo(0));

            dummy.Health.Update(5.9);
            Assert.That(dummy.Health.Current, Is.EqualTo(0));

            dummy.Health.Update(6.0);
            Assert.That(dummy.Health.Current, Is.EqualTo(500));
        }
    }
}
