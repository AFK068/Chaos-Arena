using UnityEngine;
using UnityEngine.InputSystem;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject statsPanel;

    private void Start()
    {
        AudioManager.Instance?.PlayMenuMusic();
    }

    public void OnNewRun() => GameManager.Instance.StartRun();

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
