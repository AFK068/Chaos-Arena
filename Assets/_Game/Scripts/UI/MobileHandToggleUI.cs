using ChaosArena.Shared;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
        if (!MobileControlMath.UseTouchControls)
        {
            gameObject.SetActive(false);
            return;
        }

        // The extra row shares the same panel and divider as desktop settings.
        var column = transform.parent.GetComponent<VerticalLayoutGroup>();
        column.spacing = 4f;
        ((RectTransform)column.transform).anchoredPosition = new Vector2(0f, -145f);

        if (LocalizationService.Instance != null)
            LocalizationService.Instance.LanguageChanged += OnLanguageChanged;
        RefreshLabel();
    }

    private void OnDisable()
    {
        if (LocalizationService.Instance != null)
            LocalizationService.Instance.LanguageChanged -= OnLanguageChanged;
    }

    public void ToggleHand()
    {
        MobileHandPreference.Toggle(_store);
        PlayerPrefs.Save();
        RefreshLabel();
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
