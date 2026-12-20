using ChaosArena.Shared;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject statsPanel;
    [SerializeField] private Button newRun;
    [SerializeField] private Sprite resumeLettering;

    private GameObject _confirmation;
    private int _savedFloor;
    private TMP_Text _floor, _warning;

    private void Start()
    {
        AudioManager.Instance?.PlayMenuMusic();
        _savedFloor = RunSave.Read()?.floor ?? 0;
        if (_savedFloor == 0) return;

        var resume = CopyButton(mainPanel.transform, "Button_Continue", LocalizationCatalog.Continue,
            GameManager.Instance.ContinueRun, resumeLettering);
        foreach (RectTransform row in mainPanel.transform)
        {
            if (row == resume.transform || row.name == "BestFloor") continue;
            row.anchoredPosition += Vector2.down * 56;
        }
        _floor = Caption(resume.transform, new Vector2(137, 0), new Vector2(56, 42), 13);
        _floor.lineSpacing = 18;
        Localize();
        LocalizationService.Instance.LanguageChanged += Localize;
        EventSystem.current.firstSelectedGameObject = resume.gameObject;
        resume.Select();
    }

    private void OnDestroy()
    {
        if (LocalizationService.Instance != null) LocalizationService.Instance.LanguageChanged -= Localize;
    }

    private void Localize(string language = null)
    {
        _floor.text = LocalizationService.GetText(LocalizationCatalog.Floor) + $"\n{_savedFloor:D2}";
        if (_warning != null) _warning.text = LocalizationService.FormatText("menu.replace_run", _savedFloor);
    }

    public void OnNewRun()
    {
        if (_savedFloor == 0)
        {
            GameManager.Instance.StartRun();
            return;
        }
        if (_confirmation == null)
        {
            _confirmation = new GameObject("Confirm new run", typeof(RectTransform));
            _confirmation.transform.SetParent(mainPanel.transform.parent, false);
            _confirmation.SetActive(false);
            var origin = ((RectTransform)newRun.transform).anchoredPosition;
            _warning = Caption(_confirmation.transform, origin + Vector2.up * 33, new Vector2(330, 94), 22);
            _warning.lineSpacing = 15;
            Localize();
            var replace = CopyButton(_confirmation.transform, "Replace", "menu.start_over", GameManager.Instance.StartRun);
            var cancel = CopyButton(_confirmation.transform, "Cancel", "inventory.cancel", OnBack);
            ((RectTransform)cancel.transform).anchoredPosition = origin + Vector2.down * 56;
            ((RectTransform)replace.transform).anchoredPosition = origin + Vector2.down * 113;
        }
        Open(_confirmation);
    }

    private Button CopyButton(Transform parent, string buttonName, string key, UnityAction action, Sprite sprite = null)
    {
        var button = Instantiate(newRun, parent, false);
        button.name = buttonName;
        button.onClick = new Button.ButtonClickedEvent();
        button.onClick.AddListener(action);
        var label = button.GetComponentInChildren<LocalizedText>(true);
        var lettering = label.GetComponentInChildren<Image>(true);
        lettering.sprite = sprite;
        if (sprite != null)
        {
            lettering.rectTransform.sizeDelta = new Vector2(213, 36);
            lettering.rectTransform.anchoredPosition = new Vector2(-34, 0);
            label.GetComponent<TMP_Text>().margin = new Vector4(0, 0, 62, 0);
        }
        label.SetKey(key);
        return button;
    }

    private TMP_Text Caption(Transform parent, Vector2 center, Vector2 size, float fontSize)
    {
        var text = new GameObject("Caption").AddComponent<TextMeshProUGUI>();
        text.transform.SetParent(parent, false);
        text.rectTransform.anchoredPosition = center;
        text.rectTransform.sizeDelta = size;
        text.font = newRun.GetComponentInChildren<TMP_Text>(true).font;
        text.fontSize = text.fontSizeMax = fontSize;
        text.fontSizeMin = fontSize * 0.6f;
        text.enableAutoSizing = true;
        text.color = new Color32(255, 190, 96, 255);
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        return text;
    }

    private void Update()
    {
        if (!mainPanel.activeSelf && Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            OnBack();
    }

    public void OnOpenSettings() => Open(settingsPanel);
    public void OnOpenStats() => Open(statsPanel);

    private void Open(GameObject panel)
    {
        mainPanel.SetActive(false);
        panel.SetActive(true);
    }

    public void OnBack()
    {
        if (_confirmation != null) _confirmation.SetActive(false);
        settingsPanel.SetActive(false);
        statsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void OnQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
