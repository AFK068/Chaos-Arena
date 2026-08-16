using System;
using UnityEngine;

namespace ChaosArena.Platform
{
    public interface IRuntimePauseTarget
    {
        float TimeScale { get; set; }
        bool AudioPaused { get; set; }
    }

    public sealed class UnityRuntimePauseTarget : IRuntimePauseTarget
    {
        public float TimeScale { get => Time.timeScale; set => Time.timeScale = value; }
        public bool AudioPaused { get => AudioListener.pause; set => AudioListener.pause = value; }
    }

    /// <summary>
    /// Owns only the state it changed. Overlapping local/platform/ad reasons do
    /// not restore simulation or audio until the final owner releases them.
    /// </summary>
    public sealed class RuntimePauseCoordinator
    {
        private readonly IRuntimePauseTarget _target;
        private bool _simulationOwned;
        private bool _audioOwned;
        private float _previousTimeScale;
        private bool _previousAudioPaused;

        public RuntimePauseCoordinator(IRuntimePauseTarget target) =>
            _target = target ?? throw new ArgumentNullException(nameof(target));

        public void Reconcile(bool pauseSimulation, bool pauseAudio)
        {
            if (pauseSimulation)
            {
                if (!_simulationOwned)
                {
                    _previousTimeScale = _target.TimeScale;
                    _simulationOwned = true;
                }
                if (_target.TimeScale != 0f)
                    _target.TimeScale = 0f;
            }
            else if (!pauseSimulation && _simulationOwned)
            {
                _target.TimeScale = _previousTimeScale;
                _simulationOwned = false;
            }

            if (pauseAudio)
            {
                if (!_audioOwned)
                {
                    _previousAudioPaused = _target.AudioPaused;
                    _audioOwned = true;
                }
                if (!_target.AudioPaused)
                    _target.AudioPaused = true;
            }
            else if (!pauseAudio && _audioOwned)
            {
                _target.AudioPaused = _previousAudioPaused;
                _audioOwned = false;
            }
        }

        public void Release() => Reconcile(false, false);
    }
}
