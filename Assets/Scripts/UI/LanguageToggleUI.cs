using ChaosArena.Platform;
using TMPro;
using UnityEngine;

public sealed class LanguageToggleUI : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    private void OnEnable()
    {
        if (LocalizationService.Instance != null)
        {
            LocalizationService.Instance.LanguageChanged += OnLanguageChanged;
            LocalizationService.Instance.LanguageModeChanged += RefreshLabel;
        }

        RefreshLabel();
    }

    private void OnDisable()
    {
        if (LocalizationService.Instance != null)
        {
            LocalizationService.Instance.LanguageChanged -= OnLanguageChanged;
            LocalizationService.Instance.LanguageModeChanged -= RefreshLabel;
        }
    }

    public void ToggleLanguage()
    {
        if (LocalizationService.Instance == null)
            return;

        var service = LocalizationService.Instance;
        var nextManualLanguage = LocalizationLanguagePolicy.NextLanguageMode(
            service.UsesManualLanguage, service.CurrentLanguage);
        if (nextManualLanguage == null)
            service.UsePlatformLanguage();
        else
            service.SetManualLanguage(nextManualLanguage);
    }

    public void UseRussian() => LocalizationService.Instance?.UseRussian();
    public void UseEnglish() => LocalizationService.Instance?.UseEnglish();
    public void UseTurkish() => LocalizationService.Instance?.UseTurkish();
    public void UsePlatformLanguage() => LocalizationService.Instance?.UsePlatformLanguage();
    public void ResetToAuto() => LocalizationService.Instance?.ResetToAuto();

    private void OnLanguageChanged(string _) => RefreshLabel();

    private void RefreshLabel()
    {
        if (label == null)
            return;

        var service = LocalizationService.Instance;
        var languageCode = service?.CurrentLanguage switch
        {
            LocalizationLanguagePolicy.Russian => "RU",
            LocalizationLanguagePolicy.Turkish => "TR",
            _ => "EN"
        };
        label.text = service != null && !service.UsesManualLanguage
            ? $"AUTO · {languageCode}"
            : languageCode;
    }
}
