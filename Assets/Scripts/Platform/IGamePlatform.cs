using System;

namespace ChaosArena.Platform
{
    public enum PlatformAdBreak
    {
        AfterPlayIntent,
        RunEnd
    }

    public readonly struct GamePlatformCapabilities
    {
        public GamePlatformCapabilities(
            bool interstitialAds,
            bool rewardedAds,
            bool banners,
            bool platformSave,
            bool platformLanguage)
        {
            InterstitialAds = interstitialAds;
            RewardedAds = rewardedAds;
            Banners = banners;
            PlatformSave = platformSave;
            PlatformLanguage = platformLanguage;
        }

        public bool InterstitialAds { get; }
        public bool RewardedAds { get; }
        public bool Banners { get; }
        public bool PlatformSave { get; }
        public bool PlatformLanguage { get; }
    }

    /// <summary>
    /// Small first-wave browser-platform contract. Gameplay owns only lifecycle,
    /// pause intent and natural-break ads; SDK-specific services stay in adapters.
    /// </summary>
    public interface IGamePlatform
    {
        string ProfileId { get; }
        GamePlatformCapabilities Capabilities { get; }
        bool IsReady { get; }
        string LanguageCode { get; }
        bool IsTouchDevice { get; }
        bool IsTouchDeviceKnown { get; }

        event Action<string> LanguageReady;
        event Action<bool> TouchDeviceReady;

        void NotifyMainMenuInteractive();
        void SetGameplayIntent(bool active);
        void SetLocalPause(bool paused);
        bool RequestInterstitialBefore(PlatformAdBreak adBreak, Action continuation);
        bool CancelPendingInterstitialRequest();
    }
}
