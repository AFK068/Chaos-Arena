#if CHAOS_PLATFORM_PLAYGAMA && UNITY_WEBGL
using ChaosArena.Platform;
using Playgama;
using Playgama.Modules.Advertisement;
using Playgama.Modules.Platform;
using System;
using UnityEngine;

namespace ChaosArena.PlatformAdapters
{
    /// <summary>
    /// Playgama Portal and compatible partner destinations. Destination selection
    /// is platform configuration and is recorded in the release manifest.
    /// </summary>
    public sealed class PlaygamaPlatformService : GamePlatformServiceBase
    {
        private bool _subscribed;
        private CloudProgressSyncCoordinator? _cloudSync;

        public override string ProfileId => "playgama";
        public override GamePlatformCapabilities Capabilities => new(
            interstitialAds: true,
            rewardedAds: false,
            banners: false,
            platformSave: true,
            platformLanguage: true);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            var serviceObject = new GameObject(nameof(PlaygamaPlatformService));
            serviceObject.AddComponent<PlaygamaPlatformService>();
            DontDestroyOnLoad(serviceObject);
        }

        protected override void BeginInitialization()
        {
            Bridge.platform.audioStateChanged += OnAudioStateChanged;
            Bridge.platform.pauseStateChanged += OnPauseStateChanged;
            Bridge.advertisement.interstitialStateChanged += OnInterstitialStateChanged;
            Bridge.advertisement.SetMinimumDelayBetweenInterstitial(60);
            _subscribed = true;
            SetPlatformAudioEnabled(Bridge.platform.isAudioEnabled);
            AttachProgressSync(new PlaygamaProgressTransport());
            CompleteInitialization(Bridge.platform.language);
        }

        protected override void Update()
        {
            base.Update();
            ProgressService.Shared.TickCloudSync();
        }

        protected override void ReportReady() => Bridge.platform.SendMessage(PlatformMessage.GameReady);

        protected override bool CanRequestInterstitial(PlatformAdBreak adBreak) =>
            adBreak == PlatformAdBreak.RunEnd && Bridge.advertisement.isInterstitialSupported;

        protected override void BeginInterstitial(PlatformAdBreak adBreak) =>
            Bridge.advertisement.ShowInterstitial("run_end");

        protected override void OnDestroy()
        {
            if (_subscribed)
            {
                Bridge.platform.audioStateChanged -= OnAudioStateChanged;
                Bridge.platform.pauseStateChanged -= OnPauseStateChanged;
                Bridge.advertisement.interstitialStateChanged -= OnInterstitialStateChanged;
            }
            base.OnDestroy();
        }

        private void OnAudioStateChanged(bool enabled) => SetPlatformAudioEnabled(enabled);
        private void OnPauseStateChanged(bool paused) => SetPlatformPause(paused);

        private void OnInterstitialStateChanged(InterstitialState state)
        {
            if (state is InterstitialState.Closed or InterstitialState.Failed)
                CompleteInterstitial();
        }

        private void AttachProgressSync(ICloudProgressTransport transport)
        {
            var progress = ProgressService.Shared;
            _cloudSync = new CloudProgressSyncCoordinator(
                transport,
                () => progress.SerializeSnapshot(),
                progress.TryMergeSerialized,
                () => Time.realtimeSinceStartup);
            progress.AttachCloudSync(_cloudSync);
        }

        private sealed class PlaygamaProgressTransport : ICloudProgressTransport
        {
            private const string Key = "chaos_arena.progress.v1";

            public bool IsAvailable => Bridge.storage != null;
            public void GetGuest(Action<CloudTransportResult> completed) =>
                completed(new CloudTransportResult(IsAvailable));
            public void GetData(Action<CloudTransportResult> completed) =>
                Bridge.storage.Get(Key, (success, data) =>
                    completed(new CloudTransportResult(success, data ?? string.Empty)));
            public void SetData(string serializedDocument, bool flush, Action<CloudTransportResult> completed) =>
                Bridge.storage.Set(Key, serializedDocument, success =>
                    completed(new CloudTransportResult(success)));
        }
    }
}
#endif
