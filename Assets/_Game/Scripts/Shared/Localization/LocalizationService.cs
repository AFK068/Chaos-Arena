#nullable enable annotations

using System;
using System.Globalization;
using UnityEngine;

namespace ChaosArena.Shared
{
    public sealed class LocalizationService : MonoBehaviour
    {
        private const string LanguagePreferenceKey = "settings.language.manual";

        public static LocalizationService Instance { get; private set; }

        public string CurrentLanguage { get; private set; } = LocalizationLanguagePolicy.English;

        public event Action<string>? LanguageChanged;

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

            var savedLanguage = PlayerPrefs.GetString(LanguagePreferenceKey);
            if (!string.IsNullOrEmpty(savedLanguage))
            {
                CurrentLanguage = LocalizationLanguagePolicy.NormalizeSupportedLanguage(savedLanguage);
                return;
            }

            CurrentLanguage = LocalizationLanguagePolicy.FromSystemLanguage(
                CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
            SaveLanguage();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void CycleLanguage()
        {
            CurrentLanguage = LocalizationLanguagePolicy.NextLanguage(CurrentLanguage);
            SaveLanguage();
            LanguageChanged?.Invoke(CurrentLanguage);
        }

        private void SaveLanguage()
        {
            PlayerPrefs.SetString(LanguagePreferenceKey, CurrentLanguage);
            PlayerPrefs.Save();
        }

        public static string Language => Instance != null ? Instance.CurrentLanguage : LocalizationLanguagePolicy.English;

        public static string GetText(string key) => LocalizationCatalog.Get(key, Language);

        public static string FormatText(string key, params object[] arguments) =>
            LocalizationCatalog.Format(key, Language, arguments);
    }
}
