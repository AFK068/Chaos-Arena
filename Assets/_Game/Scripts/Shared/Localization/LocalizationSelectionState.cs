#nullable enable annotations

namespace ChaosArena.Shared
{
    /// <summary>
    /// Pure selection state: system language drives auto mode, while a
    /// persisted manual choice remains authoritative until explicitly reset.
    /// </summary>
    public sealed class LocalizationSelectionState
    {
        public string SystemLanguage { get; private set; } = LocalizationLanguagePolicy.English;
        public string? ManualLanguage { get; private set; }

        public string CurrentLanguage => ManualLanguage ?? SystemLanguage;
        public bool UsesManualLanguage => ManualLanguage != null;

        public void SetSystemLanguage(string? languageCode) =>
            SystemLanguage = LocalizationLanguagePolicy.FromSystemLanguage(languageCode);

        public void SetManualLanguage(string? languageCode) =>
            ManualLanguage = LocalizationLanguagePolicy.NormalizeSupportedLanguage(languageCode);

        public void ResetToAuto() => ManualLanguage = null;
    }
}
