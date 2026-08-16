#if !CHAOS_PLATFORM_FOREIGN
using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace ChaosArena.Platform
{
    /// <summary>
    /// Minimal, fail-open Yandex Games lifecycle integration. It deliberately
    /// excludes ads, player data, saves, and translated UI content.
    /// </summary>
    public sealed class YandexPlatformService : MonoBehaviour, IGamePlatform
    {
        private const string FallbackLanguage = "en";

        public static YandexPlatformService Instance { get; private set; }

        private static event Action<string>? LanguageReadySubscribers;
        private static event Action? BridgeReadySubscribers;
        private static event Action<bool>? TouchDeviceReadySubscribers;

        /// <summary>
        /// Subscribers receive the already-known value immediately, so services
        /// created after SDK initialization do not miss the startup language.
        /// </summary>
        public static event Action<string> LanguageReady
        {
            add
            {
                LanguageReadySubscribers += value;
                if (Instance != null && Instance.IsBridgeReady)
                    Instance.InvokeLanguageSubscriber(value, Instance.LanguageCode);
            }
            remove => LanguageReadySubscribers -= value;
        }

        /// <summary>Used by optional platform features that must wait for YaGames.init.</summary>
        public static event Action BridgeReady
        {
            add
            {
                BridgeReadySubscribers += value;
                if (Instance != null && Instance.IsBridgeReady)
                    Instance.InvokeBridgeSubscriber(value);
            }
            remove => BridgeReadySubscribers -= value;
        }

        public string LanguageCode { get; private set; } = FallbackLanguage;
        public bool IsBridgeReady { get; private set; }
        public static bool IsTouchDevice { get; private set; }
        public static bool IsTouchDeviceKnown { get; private set; }

        public string ProfileId => "yandex";
        public GamePlatformCapabilities Capabilities => new(
            interstitialAds: true,
            rewardedAds: false,
            banners: false,
            platformSave: true,
            platformLanguage: true);

        bool IGamePlatform.IsReady => IsBridgeReady;
        string IGamePlatform.LanguageCode => LanguageCode;
        bool IGamePlatform.IsTouchDevice => IsTouchDevice;
        bool IGamePlatform.IsTouchDeviceKnown => IsTouchDeviceKnown;
        event Action<string> IGamePlatform.LanguageReady
        {
            add => LanguageReady += value;
            remove => LanguageReady -= value;
        }
        event Action<bool> IGamePlatform.TouchDeviceReady
        {
            add => TouchDeviceReady += value;
            remove => TouchDeviceReady -= value;
        }

        public static event Action<bool> TouchDeviceReady
        {
            add
            {
                TouchDeviceReadySubscribers += value;
                if (IsTouchDeviceKnown)
                    InvokeTouchDeviceSubscriber(value, IsTouchDevice);
            }
            remove => TouchDeviceReadySubscribers -= value;
        }

        private readonly GameplayStateMachine _state = new();
        private RuntimePauseCoordinator? _pauseCoordinator;
        private bool _menuIsInteractive;
        private bool _gameReadyReported;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void YandexGames_Initialize(string gameObjectName);

        [DllImport("__Internal")]
        private static extern void YandexGames_LoadingReady();

        [DllImport("__Internal")]
        private static extern void YandexGames_GameplayStart();

        [DllImport("__Internal")]
        private static extern void YandexGames_GameplayStop();
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (Instance != null)
                return;

            var serviceObject = new GameObject(nameof(YandexPlatformService));
            serviceObject.AddComponent<YandexPlatformService>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            _pauseCoordinator = new RuntimePauseCoordinator(new UnityRuntimePauseTarget());
            _state.GameplayStateChanged += ReportGameplayState;
            GamePlatform.Install(this);

#if UNITY_WEBGL && !UNITY_EDITOR
            YandexGames_Initialize(gameObject.name);
#else
            // Editor and non-WebGL builds stay playable without a JavaScript SDK.
            SetTouchDevice(MobileControlMath.IsTouchRuntime(
                Application.isMobilePlatform,
                SystemInfo.deviceType == DeviceType.Handheld,
                string.Empty));
            OnYandexGamesInitialized(FallbackLanguage);
#endif
        }

        private void OnDestroy()
        {
            _state.GameplayStateChanged -= ReportGameplayState;
            _pauseCoordinator?.Release();
            GamePlatform.Uninstall(this);
            if (Instance == this)
                Instance = null;
        }

        public static void NotifyMainMenuInteractive() => Instance?.MarkMainMenuInteractive();
        public static void SetGameplayIntent(bool active) => Instance?.SetGameplayIntentInternal(active);
        public static void SetLocalPause(bool paused) => Instance?.SetLocalPauseInternal(paused);

        void IGamePlatform.NotifyMainMenuInteractive() => MarkMainMenuInteractive();
        void IGamePlatform.SetGameplayIntent(bool active) => SetGameplayIntentInternal(active);
        void IGamePlatform.SetLocalPause(bool paused) => SetLocalPauseInternal(paused);
        bool IGamePlatform.RequestInterstitialBefore(PlatformAdBreak adBreak, Action continuation) =>
            YandexAdsService.RequestFullscreenBefore(continuation);
        bool IGamePlatform.CancelPendingInterstitialRequest() =>
            YandexAdsService.CancelPendingFullscreenRequest();

        private void MarkMainMenuInteractive()
        {
            _menuIsInteractive = true;
            ReportGameReadyIfPossible();
        }

        private void SetGameplayIntentInternal(bool active)
        {
            _state.SetGameplayIntent(active);
            ApplyLocalRuntimePause();
        }

        private void SetLocalPauseInternal(bool paused)
        {
            _state.SetLocalPause(paused);
            ApplyLocalRuntimePause();
        }

        // Called by the WebGL bridge via SendMessage after YaGames.init().
        public void OnYandexGamesInitialized(string languageCode)
        {
            LanguageCode = string.IsNullOrWhiteSpace(languageCode) ? FallbackLanguage : languageCode;
            IsBridgeReady = true;
            NotifyLanguageReady();
            NotifyBridgeReady();
            _state.SetBridgeReady();
            ApplyLocalRuntimePause();
            ReportGameReadyIfPossible();
        }

        // Called by the WebGL bridge with the authoritative SDK deviceInfo.type.
        public void OnYandexGamesDeviceTypeDetected(string deviceType)
        {
            SetTouchDevice(MobileControlMath.IsTouchRuntime(false, false, deviceType));
        }

        // Called by the WebGL bridge. Failure is intentionally non-fatal.
        public void OnYandexGamesError(string message)
        {
            Debug.LogWarning($"Yandex Games SDK is unavailable; continuing without platform features. {message}");
            if (!IsBridgeReady)
                OnYandexGamesInitialized(FallbackLanguage);
        }

        // Called by SDK game_api_pause/game_api_resume events.
        public void OnYandexGamesPlatformPause(string _)
        {
            _state.SetPlatformPause(true);
            ApplyLocalRuntimePause();
        }

        public void OnYandexGamesPlatformResume(string _)
        {
            _state.SetPlatformPause(false);
            ApplyLocalRuntimePause();
        }

        private void ReportGameReadyIfPossible()
        {
            if (!_menuIsInteractive || !IsBridgeReady || _gameReadyReported)
                return;

            _gameReadyReported = true;
#if UNITY_WEBGL && !UNITY_EDITOR
            YandexGames_LoadingReady();
#endif
        }

        private void ReportGameplayState(bool active)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (active)
                YandexGames_GameplayStart();
            else
                YandexGames_GameplayStop();
#endif
        }

        private void ApplyLocalRuntimePause()
        {
            // Platform resume never reactivates sound or simulation while the
            // local pause owner still holds them.
            _pauseCoordinator?.Reconcile(_state.ShouldPauseSimulation, _state.ShouldPauseAudio);
        }

        private void NotifyLanguageReady()
        {
            var subscribers = LanguageReadySubscribers;
            if (subscribers == null)
                return;

            foreach (var callback in subscribers.GetInvocationList())
            {
                if (callback is Action<string> subscriber)
                    InvokeLanguageSubscriber(subscriber, LanguageCode);
            }
        }

        private void NotifyBridgeReady()
        {
            var subscribers = BridgeReadySubscribers;
            if (subscribers == null)
                return;

            foreach (var callback in subscribers.GetInvocationList())
            {
                if (callback is Action subscriber)
                    InvokeBridgeSubscriber(subscriber);
            }
        }

        private static void SetTouchDevice(bool isTouchDevice)
        {
            IsTouchDevice = isTouchDevice;
            IsTouchDeviceKnown = true;

            var subscribers = TouchDeviceReadySubscribers;
            if (subscribers == null)
                return;

            foreach (var callback in subscribers.GetInvocationList())
            {
                if (callback is Action<bool> subscriber)
                    InvokeTouchDeviceSubscriber(subscriber, isTouchDevice);
            }
        }

        private static void InvokeTouchDeviceSubscriber(Action<bool> subscriber, bool isTouchDevice)
        {
            try
            {
                subscriber(isTouchDevice);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        private void InvokeLanguageSubscriber(Action<string> subscriber, string languageCode)
        {
            try
            {
                subscriber(languageCode);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        private void InvokeBridgeSubscriber(Action subscriber)
        {
            try
            {
                subscriber();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }
    }
}
#endif
