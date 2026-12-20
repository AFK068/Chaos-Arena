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
    private InventoryPanel _inventory;
    private float _gameSpeed;
    private bool _audioPaused;
    private bool InventoryOpen => _inventory != null && _inventory.IsOpen;

    public bool IsOverlayOpen => InventoryOpen || _isPaused || (settingsPanel != null && settingsPanel.activeSelf);
    public event Action<bool> OverlayVisibilityChanged;

    private void Start()
    {
        _inventory = new GameObject("Inventory").AddComponent<InventoryPanel>();
        _inventory.Initialize(ToggleInventory);
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard?.tabKey.wasPressedThisFrame == true || Gamepad.current?.selectButton.wasPressedThisFrame == true)
        {
            ToggleInventory();
            return;
        }
        if (keyboard?.escapeKey.wasPressedThisFrame != true &&
            !(InventoryOpen && Gamepad.current?.buttonEast.wasPressedThisFrame == true)) return;

        if (settingsPanel != null && settingsPanel.activeSelf)
            OnCloseSettings();
        else
            Toggle();
    }

    public void Toggle()
    {
        if (InventoryOpen) ToggleInventory();
        else if (_isPaused) Resume();
        else Pause();
    }

    public void ChooseReplacement(GameObject item, int price, Action<int> replace)
    {
        if (IsOverlayOpen) return;
        _inventory.OpenSwap(item, price, slot =>
        {
            ToggleInventory();
            replace(slot);
        });
        SetSimulationPaused(true);
        NotifyOverlayVisibility();
    }

    public void ToggleInventory()
    {
        if (InventoryOpen)
        {
            _inventory.Close();
            if (_isPaused) pausePanel.SetActive(true);
            else SetSimulationPaused(false);
        }
        else
        {
            if (settingsPanel != null && settingsPanel.activeSelf) return;
            if (FloorTransitionFX.Instance != null && FloorTransitionFX.Instance.IsPlaying) return;
            var boss = FloorManager.Instance.BossRoom;
            if (boss == null || wallet.GetComponent<PlayerHealth>().CurrentHealth <= 0 ||
                GameManager.Instance.CurrentRun.Result == DuelResult.Defeat) return;
            _inventory.Open(wallet.gameObject, boss);
            if (_isPaused) pausePanel.SetActive(false);
            else SetSimulationPaused(true);
        }
        NotifyOverlayVisibility();
    }

    public void Pause() => SetPaused(true);
    public void Resume() => SetPaused(false);

    private void SetPaused(bool paused)
    {
        if (InventoryOpen) ToggleInventory();
        if (paused == _isPaused) return;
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

    private void SetSimulationPaused(bool paused)
    {
        if (paused)
        {
            _gameSpeed = Time.timeScale;
            _audioPaused = AudioListener.pause;
        }
        Time.timeScale = paused ? 0f : _gameSpeed;
        AudioListener.pause = paused || _audioPaused;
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
        if (_isPaused || InventoryOpen)
            SetSimulationPaused(false);
    }

    private void NotifyOverlayVisibility()
    {
        if (_inventory != null) _inventory.ShowShortcut(!IsOverlayOpen);
        OverlayVisibilityChanged?.Invoke(IsOverlayOpen);
    }
}
