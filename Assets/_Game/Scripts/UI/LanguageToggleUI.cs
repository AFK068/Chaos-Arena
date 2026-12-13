using ChaosArena.Shared;
using TMPro;
using UnityEngine;

public sealed class LanguageToggleUI : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    private void OnEnable()
    {
        var service = LocalizationService.Instance;
        if (service == null) return;

        service.LanguageChanged += RefreshLabel;
        RefreshLabel(service.CurrentLanguage);
    }

    private void OnDisable()
    {
        if (LocalizationService.Instance != null)
            LocalizationService.Instance.LanguageChanged -= RefreshLabel;
    }

    public void ToggleLanguage() => LocalizationService.Instance?.CycleLanguage();

    private void RefreshLabel(string language)
    {
        if (label != null) label.text = language.ToUpperInvariant();
    }
}
