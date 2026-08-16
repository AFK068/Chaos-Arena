using NUnit.Framework;

namespace ChaosArena.Platform.Tests
{
    public sealed class RuntimePauseCoordinatorTests
    {
        [Test]
        public void ReleasesExactPreexistingRuntimeState()
        {
            var target = new FakeTarget { TimeScale = 0.35f, AudioPaused = true };
            var coordinator = new RuntimePauseCoordinator(target);

            coordinator.Reconcile(pauseSimulation: true, pauseAudio: true);
            target.TimeScale = 1f;
            target.AudioPaused = false;
            coordinator.Reconcile(pauseSimulation: true, pauseAudio: true);

            Assert.That(target.TimeScale, Is.Zero);
            Assert.That(target.AudioPaused, Is.True);

            coordinator.Release();
            Assert.That(target.TimeScale, Is.EqualTo(0.35f));
            Assert.That(target.AudioPaused, Is.True);
        }

        [Test]
        public void SimulationAndAudioOwnershipReleaseIndependently()
        {
            var target = new FakeTarget { TimeScale = 0.8f, AudioPaused = false };
            var coordinator = new RuntimePauseCoordinator(target);

            coordinator.Reconcile(pauseSimulation: true, pauseAudio: true);
            coordinator.Reconcile(pauseSimulation: false, pauseAudio: true);

            Assert.That(target.TimeScale, Is.EqualTo(0.8f));
            Assert.That(target.AudioPaused, Is.True);

            coordinator.Reconcile(pauseSimulation: false, pauseAudio: false);
            Assert.That(target.AudioPaused, Is.False);
        }

        private sealed class FakeTarget : IRuntimePauseTarget
        {
            public float TimeScale { get; set; }
            public bool AudioPaused { get; set; }
        }
    }
}
