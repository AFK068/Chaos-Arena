using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private string gameplayScene = "Gameplay";
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private string gameOverScene  = "GameOver";

    public RunStats CurrentRun { get; } = new RunStats();
    public HashSet<Object> PlayerInventory { get; } = new();
    public HashSet<GameObject> GladiatorInventory { get; } = new();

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
        CurrentRun.Reset();
        PlayerInventory.Clear();
        GladiatorInventory.Clear();
        SceneManager.LoadScene(gameplayScene);
    }

    public void GoToGameOver()
    {
        if (FloorManager.Player != null && FloorManager.Player.TryGetComponent<PlayerWallet>(out var wallet))
            CurrentRun.Coins = wallet.Coins;
        CurrentRun.StopTimer();
        PlayerStats.RecordRun(CurrentRun);
        SceneManager.LoadScene(gameOverScene);
    }

    public void GoToMainMenu() => SceneManager.LoadScene(mainMenuScene);

    private void HandleEnemyKilled() => CurrentRun.Kills++;

    [ContextMenu("Reset Player Stats")]
    private void ResetPlayerStats()
    {
        PlayerStats.Reset();
        Debug.Log("Player stats reset");
    }
}
