#if CHAOS_PLATFORM_GAMEMONETIZE
using ChaosArena.Platform;
using UnityEngine;

namespace ChaosArena.PlatformAdapters
{
    /// <summary>
    /// A Game ID is deliberately absent from source. Without a private build-time
    /// Resources/Platform/GameMonetizeGameId.txt, this adapter never initializes the SDK.
    /// </summary>
    public sealed class GameMonetizePlatformService : GamePlatformServiceBase
    {
        private const string ConfigurationResource = "Platform/GameMonetizeGameId";
        private GameMonetize? _sdk;
        private bool _configured;

        public override string ProfileId => _configured
            ? "gamemonetize"
            : "gamemonetize-local-unconfigured";

        public override GamePlatformCapabilities Capabilities => new(
            interstitialAds: _configured,
            rewardedAds: false,
            banners: false,
            platformSave: false,
            platformLanguage: false);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            var serviceObject = new GameObject(nameof(GameMonetizePlatformService));
            serviceObject.AddComponent<GameMonetizePlatformService>();
            DontDestroyOnLoad(serviceObject);
        }

        protected override void BeginInitialization()
        {
            var idAsset = Resources.Load<TextAsset>(ConfigurationResource);
            var gameId = idAsset != null ? idAsset.text.Trim() : string.Empty;
            if (string.IsNullOrEmpty(gameId))
            {
                Debug.LogWarning("GameMonetize profile is LOCAL_UNCONFIGURED_NOT_UPLOADABLE; SDK traffic is disabled.");
                CompleteInitialization(ResolveStartupLanguage());
                return;
            }

            var sdkObject = new GameObject("GameMonetizeSDK");
            sdkObject.SetActive(false);
            _sdk = sdkObject.AddComponent<GameMonetize>();
            _sdk.GAME_ID = gameId;
            GameMonetize.OnPauseGame += OnSdkPause;
            GameMonetize.OnResumeGame += OnSdkResume;
            _configured = true;
            sdkObject.SetActive(true);
            DontDestroyOnLoad(sdkObject);
            CompleteInitialization(ResolveStartupLanguage());
        }

        private static string ResolveStartupLanguage() =>
            LocalizationLanguagePolicy.FromSystemLanguage(Application.systemLanguage);

        protected override bool CanRequestInterstitial(PlatformAdBreak adBreak) =>
            _configured && adBreak == PlatformAdBreak.RunEnd;

        protected override void BeginInterstitial(PlatformAdBreak adBreak) => _sdk?.ShowAd();

        protected override void OnDestroy()
        {
            GameMonetize.OnPauseGame -= OnSdkPause;
            GameMonetize.OnResumeGame -= OnSdkResume;
            base.OnDestroy();
        }

        private void OnSdkPause() => SetPlatformPause(true);
        private void OnSdkResume()
        {
            SetPlatformPause(false);
            CompleteInterstitial();
        }
    }
}
#endif
