using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private string gameplayScene = "Gameplay";
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private string gameOverScene  = "GameOver";

    public RunStats CurrentRun { get; } = new RunStats();
    public ItemInventory PlayerInventory { get; } = new();
    public GladiatorLoadout GladiatorInventory { get; } = new();
    private RunSave _pendingSave;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;
        var go = new GameObject(nameof(GameManager));
        go.AddComponent<GameManager>();
    }

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Room.EnemyKilled += HandleEnemyKilled;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Room.EnemyKilled -= HandleEnemyKilled;
    }

    public void StartRun()
    {
        RunSave.Clear();
        LoadRun(null);
    }

    public void ContinueRun()
    {
        var saved = RunSave.Read();
        if (saved != null) LoadRun(saved);
    }

    private void LoadRun(RunSave saved)
    {
        _pendingSave = saved;
        CurrentRun.Reset(saved?.floor ?? 1, saved?.kills ?? 0, saved?.elapsed ?? 0);
        PlayerInventory.Clear();
        GladiatorInventory.Clear();
        SceneManager.LoadScene(gameplayScene);
    }

    public RunSave TakeSave()
    {
        var save = _pendingSave;
        _pendingSave = null;
        return save;
    }

    public void GoToGameOver()
    {
        RunSave.Clear();
        if (FloorManager.Player != null && FloorManager.Player.TryGetComponent<PlayerWallet>(out var wallet))
            CurrentRun.Coins = wallet.Collected;
        CurrentRun.StopTimer();
        PlayerStats.RecordRun(CurrentRun);
        SceneManager.LoadScene(gameOverScene);
    }

    public void GoToMainMenu()
    {
        if (FloorManager.Instance != null) FloorManager.Instance.SaveCheckpoint();
        SceneManager.LoadScene(mainMenuScene);
    }

    private void HandleEnemyKilled() => CurrentRun.Kills++;

    [ContextMenu("Reset Player Stats")]
    private void ResetPlayerStats()
    {
        PlayerStats.Reset();
        Debug.Log("Player stats reset");
    }
}
