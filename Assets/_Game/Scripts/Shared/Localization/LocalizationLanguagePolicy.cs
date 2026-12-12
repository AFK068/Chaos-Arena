#nullable enable annotations

using System;

namespace ChaosArena.Shared
{
    public static class LocalizationLanguagePolicy
    {
        public const string English = "en";
        public const string Russian = "ru";
        public const string Turkish = "tr";

        public static string FromSystemLanguage(string? languageCode)
        {
            var primaryLanguage = (languageCode ?? string.Empty)
                .Trim()
                .ToLowerInvariant()
                .Split('-', '_')[0];

            return primaryLanguage switch
            {
                "tr" => Turkish,
                "ru" or "be" or "kk" or "uk" or "uz" => Russian,
                _ => English
            };
        }

        public static string NormalizeSupportedLanguage(string? languageCode)
        {
            if (string.Equals(languageCode, Russian, StringComparison.OrdinalIgnoreCase))
                return Russian;
            if (string.Equals(languageCode, Turkish, StringComparison.OrdinalIgnoreCase))
                return Turkish;
            return English;
        }

        public static string? NextLanguageMode(bool usesManualLanguage, string? currentLanguage)
        {
            if (!usesManualLanguage)
                return English;

            return NormalizeSupportedLanguage(currentLanguage) switch
            {
                English => Russian,
                Russian => Turkish,
                _ => null
            };
        }
    }
}
