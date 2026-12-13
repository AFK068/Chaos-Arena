using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private PlayerWallet wallet;
    [SerializeField] private TMP_Text floorValue;
    [SerializeField] private TMP_Text coinValue;

    private bool _isPaused;

    public bool IsOverlayOpen => _isPaused || (settingsPanel != null && settingsPanel.activeSelf);
    public event Action<bool> OverlayVisibilityChanged;

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (settingsPanel != null && settingsPanel.activeSelf)
            OnCloseSettings();
        else
            Toggle();
    }

    public void Toggle()
    {
        if (_isPaused) Resume();
        else Pause();
    }

    public void Pause() => SetPaused(true);
    public void Resume() => SetPaused(false);

    private void SetPaused(bool paused)
    {
        if (paused)
        {
            floorValue.text = FloorManager.FloorNumber.ToString("D2");
            coinValue.text = wallet.Coins.ToString();
        }
        _isPaused = paused;
        SetSimulationPaused(paused);
        if (pausePanel != null) pausePanel.SetActive(paused);
        NotifyOverlayVisibility();
    }

    private static void SetSimulationPaused(bool paused)
    {
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;
    }

    public void OnContinue() => Resume();

    public void OnOpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(false);
        NotifyOverlayVisibility();
    }

    public void OnCloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(true);
        NotifyOverlayVisibility();
    }

    public void OnQuit()
    {
        Resume();
        GameManager.Instance.GoToMainMenu();
    }

    void OnDestroy()
    {
        if (_isPaused)
            SetSimulationPaused(false);
    }

    private void NotifyOverlayVisibility() => OverlayVisibilityChanged?.Invoke(IsOverlayOpen);
}
