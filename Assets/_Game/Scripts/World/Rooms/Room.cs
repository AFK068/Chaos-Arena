using System.Collections;
using UnityEngine;

public enum RoomState { Unvisited, Active, Cleared }

public class Room : MonoBehaviour
{
    [SerializeField] private Colosseum arena;
    [SerializeField] private ArenaReturn returnMarker;
    [SerializeField] private Gladiator gladiatorPrefab;
    // Точки появления игрока при входе с каждой стороны: [0]=North [1]=South [2]=East [3]=West
    [SerializeField] private Transform[] entryPoints = new Transform[4];

    public RoomState State { get; private set; } = RoomState.Unvisited;
    public FloorNode Node { get; private set; }
    public Gladiator Ally { get; private set; }
    public Vector3 Center => transform.position;
    public GameObject BossBackdrop => Node.type == RoomType.Boss ? arena.gameObject : null;

    public static event System.Action EnemyKilled;
    public event System.Action OnLeft;

    public void NotifyLeft()
    {
        arena.enabled = false;
        OnLeft?.Invoke();
    }

    public Vector3 GetEntryPosition(Direction entryDirection) =>
        entryPoints[(int)entryDirection] != null
            ? entryPoints[(int)entryDirection].position
            : Center;

    private RoomSpawner _spawner;
    private int _aliveEnemies;

    private void Awake()
    {
        _spawner = GetComponent<RoomSpawner>();
    }

    public void Initialize(FloorNode node)
    {
        Node = node;
        arena.Initialize(node);
        returnMarker?.Initialize(node);
        BossBackdrop?.SetActive(false);
    }

    public void OnRoomEntered()
    {
        arena.enabled = true;
        if (Node.type == RoomType.Boss)
            AudioManager.Instance?.PlayBossMusic();
        else
            AudioManager.Instance?.PlayGameplayMusic();

        if (State != RoomState.Unvisited) return;
        State = RoomState.Active;

        if (Node.type == RoomType.Boss && gladiatorPrefab != null)
        {
            arena.SetDoorsLocked(true);
            StartCoroutine(StartArenaFight());
            return;
        }

        SpawnEnemies();
    }

    public Vector2 GladiatorLanding(Vector2 entry)
    {
        Vector2 inward = (Vector2)Center - entry;
        // С боковых входов значки над гладиатором должны оставаться выше героя.
        return Mathf.Abs(inward.x) > Mathf.Abs(inward.y)
            ? entry + Vector2.up * 1.65f + inward.normalized * 0.9f
            : entry + Vector2.right * 1.8f;
    }

    private IEnumerator StartArenaFight()
    {
        PickupNotificationUI.Hide();
        Vector2 landing = GladiatorLanding(FloorManager.Player.position);
        yield return new WaitForSeconds(0.5f);

        Ally = Instantiate(gladiatorPrefab, landing, Quaternion.identity, FloorManager.RuntimeRoot);
        yield return Ally.Arrive((Vector2)Center - landing, GameManager.Instance.GladiatorInventory);
        SpawnEffect.Play(Center, 2.5f);
        yield return new WaitForSeconds(0.45f);
        SpawnEnemies();
    }

    private void SpawnEnemies()
    {
        bool needsClearing = Node.type is RoomType.Normal or RoomType.Boss or RoomType.Gauntlet;
        if (needsClearing && _spawner != null)
            _aliveEnemies = _spawner.Spawn(Node.data, OnEnemyDied);

        if (_aliveEnemies > 0) arena.SetDoorsLocked(true);
        else ClearRoom();
    }

    public void RegisterSummon(EnemyHealth enemy)
    {
        _aliveEnemies++;
        enemy.Died += OnEnemyDied;
    }

    private void OnEnemyDied()
    {
        if (--_aliveEnemies == 0) ClearRoom();
        EnemyKilled?.Invoke();
    }

    private void ClearRoom()
    {
        if (State == RoomState.Cleared) return;
        State = RoomState.Cleared;
        arena.SetDoorsLocked(false);

        if (Node.type == RoomType.Boss)
            SpawnBossLoot();
    }

    private void SpawnBossLoot()
    {
        const float horizontalOffset = 4f;

        var chestPos = Center + new Vector3(-horizontalOffset, 0f, 0f);
        var portalPos = Center + new Vector3(horizontalOffset, 0f, 0f);

        StartCoroutine(SpawnWithEffect(FloorManager.Instance.BossChestPrefab, chestPos));
        StartCoroutine(SpawnWithEffect(FloorManager.Instance.PortalPrefab, portalPos));
    }

    private IEnumerator SpawnWithEffect(GameObject prefab, Vector3 pos)
    {
        if (prefab == null) yield break;
        float delay = SpawnEffect.Play(pos, 2f);
        if (delay > 0f) yield return new WaitForSeconds(delay);
        Instantiate(prefab, pos, Quaternion.identity, FloorManager.RuntimeRoot);
    }
}
