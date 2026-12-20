using ChaosArena.Shared;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(TMP_Text))]
public sealed class LocalizedText : MonoBehaviour
{
    [SerializeField] private string key;
    [SerializeField] private TMP_Text targetText;
    [SerializeField] private Image russianLettering;

    public string Key => key;

    public void SetKey(string value)
    {
        key = value;
        Refresh();
    }

    private void Awake()
    {
        if (targetText == null)
            targetText = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        if (LocalizationService.Instance != null)
            LocalizationService.Instance.LanguageChanged += OnLanguageChanged;

        Refresh();
    }

    private void OnDisable()
    {
        if (LocalizationService.Instance != null)
            LocalizationService.Instance.LanguageChanged -= OnLanguageChanged;
    }

    public void Refresh()
    {
        if (targetText == null || string.IsNullOrWhiteSpace(key)) return;
        targetText.text = LocalizationService.GetText(key);
        if (russianLettering == null) return;

        bool useArtwork = russianLettering.sprite != null && LocalizationService.Language == LocalizationLanguagePolicy.Russian;
        russianLettering.enabled = useArtwork;
        targetText.enabled = !useArtwork;
    }

    private void OnLanguageChanged(string _) => Refresh();
}
