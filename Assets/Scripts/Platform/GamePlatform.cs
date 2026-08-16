using System;

namespace ChaosArena.Platform
{
    /// <summary>Gameplay-facing facade. Exactly one build-profile adapter installs itself.</summary>
    public static class GamePlatform
    {
        private static readonly IGamePlatform Fallback = new UnavailableGamePlatform();
        private static IGamePlatform _active = Fallback;
        private static event Action<string>? LanguageReadySubscribers;
        private static event Action<bool>? TouchDeviceReadySubscribers;

        public static string ProfileId => _active.ProfileId;
        public static GamePlatformCapabilities Capabilities => _active.Capabilities;
        public static bool IsReady => _active.IsReady;
        public static string LanguageCode => _active.LanguageCode;
        public static bool IsTouchDevice => _active.IsTouchDevice;
        public static bool IsTouchDeviceKnown => _active.IsTouchDeviceKnown;

        public static event Action<string> LanguageReady
        {
            add
            {
                LanguageReadySubscribers += value;
                if (_active.IsReady)
                    InvokeSafely(value, _active.LanguageCode);
            }
            remove => LanguageReadySubscribers -= value;
        }

        public static event Action<bool> TouchDeviceReady
        {
            add
            {
                TouchDeviceReadySubscribers += value;
                if (_active.IsTouchDeviceKnown)
                    InvokeSafely(value, _active.IsTouchDevice);
            }
            remove => TouchDeviceReadySubscribers -= value;
        }

        public static void Install(IGamePlatform platform)
        {
            if (platform == null)
                throw new ArgumentNullException(nameof(platform));
            if (!ReferenceEquals(_active, Fallback) && !ReferenceEquals(_active, platform))
                throw new InvalidOperationException($"A game platform is already installed: {_active.ProfileId}");

            if (ReferenceEquals(_active, platform))
                return;

            _active = platform;
            _active.LanguageReady += ForwardLanguageReady;
            _active.TouchDeviceReady += ForwardTouchDeviceReady;
        }

        public static void Uninstall(IGamePlatform platform)
        {
            if (!ReferenceEquals(_active, platform))
                return;

            _active.LanguageReady -= ForwardLanguageReady;
            _active.TouchDeviceReady -= ForwardTouchDeviceReady;
            _active = Fallback;
        }

        public static void NotifyMainMenuInteractive() => _active.NotifyMainMenuInteractive();
        public static void SetGameplayIntent(bool active) => _active.SetGameplayIntent(active);
        public static void SetLocalPause(bool paused) => _active.SetLocalPause(paused);

        public static bool RequestInterstitialBefore(PlatformAdBreak adBreak, Action continuation)
        {
            if (continuation == null)
                throw new ArgumentNullException(nameof(continuation));
            return _active.RequestInterstitialBefore(adBreak, continuation);
        }

        public static bool CancelPendingInterstitialRequest() => _active.CancelPendingInterstitialRequest();

        private static void ForwardLanguageReady(string languageCode)
        {
            var subscribers = LanguageReadySubscribers;
            if (subscribers == null)
                return;
            foreach (var callback in subscribers.GetInvocationList())
                if (callback is Action<string> subscriber)
                    InvokeSafely(subscriber, languageCode);
        }

        private static void ForwardTouchDeviceReady(bool isTouchDevice)
        {
            var subscribers = TouchDeviceReadySubscribers;
            if (subscribers == null)
                return;
            foreach (var callback in subscribers.GetInvocationList())
                if (callback is Action<bool> subscriber)
                    InvokeSafely(subscriber, isTouchDevice);
        }

        private static void InvokeSafely<T>(Action<T> callback, T value)
        {
            try
            {
                callback(value);
            }
            catch (Exception exception)
            {
                UnityEngine.Debug.LogException(exception);
            }
        }

        private sealed class UnavailableGamePlatform : IGamePlatform
        {
            public string ProfileId => "unavailable";
            public GamePlatformCapabilities Capabilities => default;
            public bool IsReady => false;
            public string LanguageCode => LocalizationLanguagePolicy.English;
            public bool IsTouchDevice => false;
            public bool IsTouchDeviceKnown => false;
            public event Action<string>? LanguageReady { add { } remove { } }
            public event Action<bool>? TouchDeviceReady { add { } remove { } }
            public void NotifyMainMenuInteractive() { }
            public void SetGameplayIntent(bool active) { }
            public void SetLocalPause(bool paused) { }
            public bool RequestInterstitialBefore(PlatformAdBreak adBreak, Action continuation)
            {
                continuation();
                return true;
            }
            public bool CancelPendingInterstitialRequest() => false;
        }
    }
}
