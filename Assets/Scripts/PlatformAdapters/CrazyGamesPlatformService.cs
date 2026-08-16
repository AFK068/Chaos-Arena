#if CHAOS_PLATFORM_CRAZYGAMES
using ChaosArena.Platform;
using CrazyGames;
using System;
using UnityEngine;

namespace ChaosArena.PlatformAdapters
{
    /// <summary>CrazyGames Basic profile: lifecycle and language only; ads remain disabled.</summary>
    public sealed class CrazyGamesPlatformService : GamePlatformServiceBase
    {
        private bool _sdkInitialized;
        private CloudProgressSyncCoordinator? _cloudSync;

        public override string ProfileId => "crazygames-basic";
        public override GamePlatformCapabilities Capabilities => new(
            interstitialAds: false,
            rewardedAds: false,
            banners: false,
            platformSave: true,
            platformLanguage: true);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            var serviceObject = new GameObject(nameof(CrazyGamesPlatformService));
            serviceObject.AddComponent<CrazyGamesPlatformService>();
            DontDestroyOnLoad(serviceObject);
        }

        protected override void BeginInitialization()
        {
            if (!CrazySDK.IsAvailable)
            {
                CompleteInitialization(LocalizationLanguagePolicy.English);
                return;
            }

            CrazySDK.Init(() =>
            {
                _sdkInitialized = true;
                var locale = CrazySDK.User.SystemInfo?.locale;
                AttachProgressSync(new CrazyGamesProgressTransport());
                CompleteInitialization(locale);
            });
        }

        protected override void Update()
        {
            base.Update();
            ProgressService.Shared.TickCloudSync();
        }

        protected override void ReportGameplayState(bool active)
        {
            if (!_sdkInitialized)
                return;
            if (active)
                CrazySDK.Game.GameplayStart();
            else
                CrazySDK.Game.GameplayStop();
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

        private sealed class CrazyGamesProgressTransport : ICloudProgressTransport
        {
            private const string Key = "chaos_arena.progress.v1";

            public bool IsAvailable => CrazySDK.IsInitialized;
            public void GetGuest(Action<CloudTransportResult> completed) =>
                completed(new CloudTransportResult(IsAvailable));
            public void GetData(Action<CloudTransportResult> completed)
            {
                try
                {
                    completed(new CloudTransportResult(true, CrazySDK.Data.GetString(Key, string.Empty)));
                }
                catch
                {
                    completed(new CloudTransportResult(false));
                }
            }
            public void SetData(string serializedDocument, bool flush, Action<CloudTransportResult> completed)
            {
                try
                {
                    CrazySDK.Data.SetString(Key, serializedDocument);
                    completed(new CloudTransportResult(true));
                }
                catch
                {
                    completed(new CloudTransportResult(false));
                }
            }
        }
    }
}
#endif
