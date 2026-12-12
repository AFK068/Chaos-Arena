#nullable enable annotations

using System;
using System.Globalization;
using UnityEngine;

namespace ChaosArena.Shared
{
    public sealed class LocalizationService : MonoBehaviour
    {
        public const string ManualLanguagePreferenceKey = "settings.language.manual";

        public static LocalizationService Instance { get; private set; }

        private readonly LocalizationSelectionState _selection = new();
        private string _currentLanguage = LocalizationLanguagePolicy.English;

        public string CurrentLanguage => _currentLanguage;
        public bool UsesManualLanguage => _selection.UsesManualLanguage;

        public event Action<string>? LanguageChanged;
        public event Action? LanguageModeChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (Instance != null)
                return;

            var serviceObject = new GameObject(nameof(LocalizationService));
            serviceObject.AddComponent<LocalizationService>();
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

            _selection.SetSystemLanguage(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
            if (PlayerPrefs.HasKey(ManualLanguagePreferenceKey))
                _selection.SetManualLanguage(PlayerPrefs.GetString(ManualLanguagePreferenceKey));

            ApplyCurrentLanguage(notify: false);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void UseRussian() => SetManualLanguage(LocalizationLanguagePolicy.Russian);
        public void UseEnglish() => SetManualLanguage(LocalizationLanguagePolicy.English);
        public void UseTurkish() => SetManualLanguage(LocalizationLanguagePolicy.Turkish);

        public void SetManualLanguage(string languageCode)
        {
            var modeChanged = !_selection.UsesManualLanguage;
            _selection.SetManualLanguage(languageCode);
            PlayerPrefs.SetString(ManualLanguagePreferenceKey, _selection.CurrentLanguage);
            PlayerPrefs.Save();
            ApplyCurrentLanguage();
            if (modeChanged)
                LanguageModeChanged?.Invoke();
        }

        public void ResetToAuto()
        {
            var modeChanged = _selection.UsesManualLanguage;
            _selection.SetSystemLanguage(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
            _selection.ResetToAuto();
            PlayerPrefs.DeleteKey(ManualLanguagePreferenceKey);
            PlayerPrefs.Save();
            ApplyCurrentLanguage();
            if (modeChanged)
                LanguageModeChanged?.Invoke();
        }

        public string Get(string key) => LocalizationCatalog.Get(key, CurrentLanguage);
        public string Format(string key, params object[] arguments) => LocalizationCatalog.Format(key, CurrentLanguage, arguments);

        public static string GetText(string key) =>
            Instance != null ? Instance.Get(key) : LocalizationCatalog.Get(key, LocalizationLanguagePolicy.English);

        public static string FormatText(string key, params object[] arguments) =>
            Instance != null
                ? Instance.Format(key, arguments)
                : LocalizationCatalog.Format(key, LocalizationLanguagePolicy.English, arguments);

        private void ApplyCurrentLanguage(bool notify = true)
        {
            var nextLanguage = _selection.CurrentLanguage;
            if (_currentLanguage == nextLanguage)
                return;

            _currentLanguage = nextLanguage;
            if (notify)
                LanguageChanged?.Invoke(_currentLanguage);
        }
    }
}
