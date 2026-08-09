using ChaosArena.Platform;
using TMPro;
using UnityEngine;

/// <summary>
/// Settings-only control for choosing which hand owns the movement stick.
/// The row collapses on known non-touch runtimes so desktop settings do not
/// expose an option that has no effect.
/// </summary>
public sealed class MobileHandToggleUI : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    private readonly PlayerPrefsMobileHandStore _store = new();

    private void OnEnable()
    {
        if (LocalizationService.Instance != null)
            LocalizationService.Instance.LanguageChanged += OnLanguageChanged;
        YandexPlatformService.TouchDeviceReady += OnTouchDeviceReady;

        if (gameObject.activeSelf)
            RefreshLabel();
    }

    private void OnDisable()
    {
        YandexPlatformService.TouchDeviceReady -= OnTouchDeviceReady;
        if (LocalizationService.Instance != null)
            LocalizationService.Instance.LanguageChanged -= OnLanguageChanged;
    }

    public void ToggleHand()
    {
        MobileHandPreference.Toggle(_store);
        PlayerPrefs.Save();
        RefreshLabel();
    }

    private void OnTouchDeviceReady(bool isTouchDevice)
    {
        if (!isTouchDevice)
            gameObject.SetActive(false);
    }

    private void OnLanguageChanged(string _) => RefreshLabel();

    private void RefreshLabel()
    {
        if (label == null)
            return;

        var key = MobileHandPreference.Load(_store) == MobileHand.Left
            ? LocalizationCatalog.MobileHandLeft
            : LocalizationCatalog.MobileHandRight;
        label.text = LocalizationService.GetText(key);
    }

    private sealed class PlayerPrefsMobileHandStore : IMobileHandPreferenceStore
    {
        public string GetString(string key, string defaultValue) => PlayerPrefs.GetString(key, defaultValue);
        public void SetString(string key, string value) => PlayerPrefs.SetString(key, value);
    }
}
