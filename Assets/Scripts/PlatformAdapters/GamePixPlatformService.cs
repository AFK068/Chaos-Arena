#if CHAOS_PLATFORM_GAMEPIX
using ChaosArena.Platform;
using GamePix;
using UnityEngine;

namespace ChaosArena.PlatformAdapters
{
    public sealed class GamePixPlatformService : GamePlatformServiceBase
    {
        public override string ProfileId => "gamepix";
        public override GamePlatformCapabilities Capabilities => new(
            interstitialAds: true,
            rewardedAds: false,
            banners: false,
            platformSave: false,
            platformLanguage: true);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            var serviceObject = new GameObject(nameof(GamePixPlatformService));
            serviceObject.AddComponent<GamePixPlatformService>();
            DontDestroyOnLoad(serviceObject);
        }

        protected override void BeginInitialization() =>
            CompleteInitialization(LocalizationLanguagePolicy.FromSystemLanguage(Gpx.CurrentLanguage));

        protected override bool CanRequestInterstitial(PlatformAdBreak adBreak) =>
            adBreak == PlatformAdBreak.RunEnd;

        protected override void BeginInterstitial(PlatformAdBreak adBreak) =>
            Gpx.Ads.InterstitialAd(CompleteInterstitial, CompleteInterstitial);
    }
}
#endif
