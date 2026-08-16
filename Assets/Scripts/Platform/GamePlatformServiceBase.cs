using System;
using UnityEngine;

namespace ChaosArena.Platform
{
    public abstract class GamePlatformServiceBase : MonoBehaviour, IGamePlatform
    {
        public const float DefaultInitializationTimeoutSeconds = 8f;
        public const float DefaultAdTimeoutSeconds = 30f;

        private readonly GameplayStateMachine _state = new();
        private RuntimePauseCoordinator? _pauseCoordinator;
        private bool _browserPaused;
        private bool _platformAudioDisabled;
        private bool _menuInteractive;
        private bool _readyReported;
        private bool _initializationPending;
        private float _initializationDeadline;
        private Action? _pendingAdContinuation;
        private float _adDeadline;

        public abstract string ProfileId { get; }
        public abstract GamePlatformCapabilities Capabilities { get; }
        public bool IsReady { get; private set; }
        public string LanguageCode { get; private set; } = LocalizationLanguagePolicy.English;
        public bool IsTouchDevice { get; private set; }
        public bool IsTouchDeviceKnown { get; private set; }

        public event Action<string>? LanguageReady;
        public event Action<bool>? TouchDeviceReady;

        protected virtual void Awake()
        {
            _pauseCoordinator = new RuntimePauseCoordinator(new UnityRuntimePauseTarget());
            _state.GameplayStateChanged += OnGameplayStateChanged;
            GamePlatform.Install(this);
            SetTouchDevice(DetectTouchRuntime());
            _initializationPending = true;
            _initializationDeadline = Time.realtimeSinceStartup + DefaultInitializationTimeoutSeconds;
        }

        protected virtual void Start()
        {
            try
            {
                BeginInitialization();
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"{ProfileId} initialization failed open: {exception.GetType().Name}");
                CompleteInitialization(LocalizationLanguagePolicy.English);
            }
        }

        protected virtual void Update()
        {
            var now = Time.realtimeSinceStartup;
            if (_initializationPending && now >= _initializationDeadline)
            {
                Debug.LogWarning($"{ProfileId} initialization timed out; continuing without platform services.");
                CompleteInitialization(LocalizationLanguagePolicy.English);
            }

            if (_pendingAdContinuation != null && now >= _adDeadline)
                CompleteInterstitial();

            // Reassert only states this adapter owns if an SDK changes the
            // Unity globals directly between callbacks.
            ApplyRuntimePause();
        }

        protected virtual void OnDestroy()
        {
            _state.GameplayStateChanged -= OnGameplayStateChanged;
            CancelPendingInterstitialRequest();
            _pauseCoordinator?.Release();
            GamePlatform.Uninstall(this);
        }

        protected virtual void OnApplicationFocus(bool hasFocus) => SetBrowserPause(!hasFocus);
        protected virtual void OnApplicationPause(bool pauseStatus) => SetBrowserPause(pauseStatus);

        protected abstract void BeginInitialization();
        protected virtual void ReportReady() { }
        protected virtual void ReportGameplayState(bool active) { }
        protected virtual bool CanRequestInterstitial(PlatformAdBreak adBreak) => false;
        protected virtual void BeginInterstitial(PlatformAdBreak adBreak) => CompleteInterstitial();
        protected virtual void OnInterstitialCancelled() { }

        public void NotifyMainMenuInteractive()
        {
            _menuInteractive = true;
            ReportReadyIfPossible();
        }

        public void SetGameplayIntent(bool active)
        {
            _state.SetGameplayIntent(active);
            ApplyRuntimePause();
        }

        public void SetLocalPause(bool paused)
        {
            _state.SetLocalPause(paused);
            ApplyRuntimePause();
        }

        public bool RequestInterstitialBefore(PlatformAdBreak adBreak, Action continuation)
        {
            if (continuation == null)
                throw new ArgumentNullException(nameof(continuation));
            if (_pendingAdContinuation != null)
                return false;
            if (!CanRequestInterstitial(adBreak))
            {
                InvokeContinuation(continuation);
                return true;
            }

            _pendingAdContinuation = continuation;
            _adDeadline = Time.realtimeSinceStartup + DefaultAdTimeoutSeconds;
            _state.SetAdPause(true);
            ApplyRuntimePause();
            try
            {
                BeginInterstitial(adBreak);
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"{ProfileId} interstitial failed open: {exception.GetType().Name}");
                CompleteInterstitial();
            }
            return true;
        }

        public bool CancelPendingInterstitialRequest()
        {
            if (_pendingAdContinuation == null)
                return false;
            _pendingAdContinuation = null;
            _state.SetAdPause(false);
            ApplyRuntimePause();
            OnInterstitialCancelled();
            return true;
        }

        protected void CompleteInitialization(string? languageCode)
        {
            if (!_initializationPending && IsReady)
                return;
            _initializationPending = false;
            IsReady = true;
            LanguageCode = LocalizationLanguagePolicy.FromSdkLanguage(languageCode);
            LanguageReady?.Invoke(LanguageCode);
            _state.SetBridgeReady();
            ApplyRuntimePause();
            ReportReadyIfPossible();
        }

        protected void SetTouchDevice(bool isTouchDevice)
        {
            IsTouchDevice = isTouchDevice;
            IsTouchDeviceKnown = true;
            TouchDeviceReady?.Invoke(isTouchDevice);
        }

        protected void SetPlatformPause(bool paused)
        {
            _state.SetPlatformPause(paused);
            ApplyRuntimePause();
        }

        protected void SetPlatformAudioEnabled(bool enabled)
        {
            _platformAudioDisabled = !enabled;
            ApplyRuntimePause();
        }

        protected void CompleteInterstitial()
        {
            var continuation = _pendingAdContinuation;
            if (continuation == null)
                return;
            _pendingAdContinuation = null;
            _state.SetAdPause(false);
            ApplyRuntimePause();
            InvokeContinuation(continuation);
        }

        private void ReportReadyIfPossible()
        {
            if (!IsReady || !_menuInteractive || _readyReported)
                return;
            _readyReported = true;
            ReportReady();
        }

        private void OnGameplayStateChanged(bool active)
        {
            ReportGameplayState(active);
            ApplyRuntimePause();
        }

        private void SetBrowserPause(bool paused)
        {
            _browserPaused = paused;
            ApplyRuntimePause();
        }

        private void ApplyRuntimePause()
        {
            _pauseCoordinator?.Reconcile(
                _state.ShouldPauseSimulation || _browserPaused,
                _state.ShouldPauseAudio || _browserPaused || _platformAudioDisabled);
        }

        private static bool DetectTouchRuntime() => MobileControlMath.IsTouchRuntime(
            Application.isMobilePlatform,
            SystemInfo.deviceType == DeviceType.Handheld,
            string.Empty);

        private static void InvokeContinuation(Action continuation)
        {
            try
            {
                continuation();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }
    }
}
