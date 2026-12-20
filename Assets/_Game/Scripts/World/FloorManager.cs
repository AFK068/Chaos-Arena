using System.Collections.Generic;
using System.Linq;
using ChaosArena.Shared;
using UnityEngine;

public class FloorManager : MonoBehaviour
{
    public static FloorManager Instance { get; private set; }

    [SerializeField] private FloorGenerator generator;
    [SerializeField] private RoomDataPool[] floorPools;
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private Transform player;
    [SerializeField] private MinimapUI minimap;

    [SerializeField] private GameObject portalPrefab;
    [SerializeField] private GameObject bossChestPrefab;

    public GameObject PortalPrefab => portalPrefab;
    public GameObject BossChestPrefab => bossChestPrefab;
    public CameraFollow CameraFollowRef => cameraFollow;

    public int CurrentFloor { get; private set; } = 1;
    public Room BossRoom { get; private set; }
    public RunSave Checkpoint { get; private set; }
    private bool _saveRequested;

    public static int FloorNumber => Instance != null ? Instance.CurrentFloor : 1;
    public static Transform Player => Instance != null ? Instance.player : GameObject.FindWithTag("Player")?.transform;
    public static Transform RuntimeRoot => Instance != null ? Instance._runtimeRoot : null;
    public static Room CurrentRoom => Instance != null ? Instance._currentRoom : null;

    public static Transform ClosestFighter(Vector3 position)
    {
        var hero = Player;
        var ally = CurrentRoom?.Ally;
        if (hero == null || ally == null || !ally.isActiveAndEnabled) return hero;
        return (ally.transform.position - position).sqrMagnitude < (hero.position - position).sqrMagnitude
            ? ally.transform : hero;
    }

    private List<FloorNode> _nodes;
    private readonly Dictionary<int, Room> _rooms = new();
    private readonly BossRotation _bosses = new();
    private Room _currentRoom;
    private bool _transitioning;
    private bool _tutorialShownForFloor;
    private Transform _runtimeRoot;

    private RoomDataPool ActivePool =>
        floorPools != null && floorPools.Length > 0
            ? floorPools[Mathf.Clamp(CurrentFloor - 1, 0, floorPools.Length - 1)]
            : null;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        player.GetComponent<PlayerHealth>().OnPlayerDied += RunSave.Clear;
        var saved = GameManager.Instance.TakeSave();
        if (saved != null)
        {
            CurrentFloor = saved.floor;
            GenerateFloor(saved);
            return;
        }
        GenerateFloor();

        if (FloorTransitionFX.Instance == null)
            new GameObject("FloorTransitionFX").AddComponent<FloorTransitionFX>();
        FloorTransitionFX.Instance.PlayFromBlack(CurrentFloor, null);
    }

    public void GenerateFloor(RunSave saved = null)
    {
        _tutorialShownForFloor = false;
        foreach (var room in _rooms.Values)
        {
            if (room == null) continue;
            room.gameObject.SetActive(false);
            Destroy(room.gameObject);
        }
        _rooms.Clear();
        BossRoom = null;
        _currentRoom = null;

        if (_runtimeRoot != null)
        {
            _runtimeRoot.gameObject.SetActive(false);
            Destroy(_runtimeRoot.gameObject);
        }
        _runtimeRoot = new GameObject("FloorRuntime").transform;
        _runtimeRoot.SetParent(transform, false);

        if (ActivePool == null) { Debug.LogError("FloorManager: назначь хотя бы один пул в floorPools!"); return; }

        var game = GameManager.Instance;
        Checkpoint = saved ?? new RunSave { floor = CurrentFloor, seed = Random.Range(1, int.MaxValue) };
        var boss = saved == null ? _bosses.Next(ActivePool.bossRooms)
            : _bosses.Restore(ActivePool.bossRooms, saved.bosses);
        if (boss == null)
        {
            Debug.LogWarning("Saved boss no longer exists. Returning to menu.");
            RunSave.Clear();
            game.GoToMainMenu();
            return;
        }
        Checkpoint.bosses = _bosses.History;
        if (saved == null) game.GladiatorInventory.Roll(CurrentFloor, LootPool.Shared.Items);
        else saved.RestorePlayer(game, player.gameObject);

        var random = Random.state;
        try
        {
            Random.InitState(Checkpoint.seed);
            _nodes = generator.Generate(ActivePool, guaranteeChest: true);
            foreach (var node in _nodes)
            {
                node.data = node.type == RoomType.Boss ? boss : ActivePool.GetRandom(node.type);
                CreateRoom(node);
            }
        }
        finally { Random.state = random; }

        minimap.BuildMinimap(_nodes);
        if (saved != null)
        {
            foreach (int id in saved.cleared)
            {
                if (!_rooms.TryGetValue(id, out var cleared)) continue;
                cleared.RestoreCleared();
                minimap.RevealRoom(id);
            }
            foreach (var drop in saved.drops) GroundLoot.Restore(drop);
        }

        var startRoom = _rooms.GetValueOrDefault(Checkpoint.room, _rooms[0]);
        Vector3 position = Checkpoint.position;
        if (saved == null || (position - startRoom.Center).sqrMagnitude > 144f) position = startRoom.Center;
        player.position = position;
        player.GetComponent<Rigidbody2D>().position = position;
        Physics2D.SyncTransforms();
        AstarPath.active.Scan();
        cameraFollow.SnapToRoom(startRoom);
        EnterRoom(startRoom);
        if (saved != null && startRoom == BossRoom && BossRoom.State == RoomState.Cleared)
        {
            if (saved.victory)
            {
                game.CurrentRun.Result = DuelResult.Victory;
                player.GetComponent<PlayerHealth>().FinishDuel();
                Instantiate(portalPrefab, BossRoom.Center, Quaternion.identity, _runtimeRoot);
            }
            else BossRoom.OfferBossRewards();
        }
        if (saved == null || saved.cleared.Length <= 1) ShowFirstRoomTutorial(startRoom);
    }

    private void CreateRoom(FloorNode node)
    {
        if (node.data?.roomPrefab == null)
        {
            Debug.LogWarning($"FloorManager: нет prefab для типа {node.type} на этаже {CurrentFloor}");
            return;
        }

        var roomGO = Instantiate(node.data.roomPrefab, GridToWorld(node.gridPos), Quaternion.identity);
        var room = roomGO.GetComponent<Room>();
        room.Initialize(node);
        if (node.type == RoomType.Boss) BossRoom = room;
        _rooms[node.id] = room;
    }

    public void GoToNextFloor()
    {
        CurrentFloor++;
        GameManager.Instance.CurrentRun.Floor = CurrentFloor;
        GameManager.Instance.CurrentRun.Result = DuelResult.None;
        GenerateFloor();
    }

    public void TransitionToRoom(int targetNodeId, Direction fromDirection)
    {
        if (_transitioning) return;
        if (!_rooms.TryGetValue(targetNodeId, out var targetRoom)) return;

        _transitioning = true;

        _currentRoom?.NotifyLeft();

        Direction entryDir = FloorNode.Opposite(fromDirection);
        player.position = targetRoom.GetEntryPosition(entryDir);
        cameraFollow.PanToRoom(targetRoom);
        EnterRoom(targetRoom);

        _transitioning = false;
    }

    private void EnterRoom(Room room)
    {
        _currentRoom = room;
        // Snapshot the entrance before spawning enemies. Never save a partial fight.
        if (room.State == RoomState.Unvisited && room.NeedsClearing) SaveCheckpoint();
        else RequestSave();
        room.OnRoomEntered();
        minimap.RevealRoom(room.Node.id);
        minimap.SetCurrentRoom(room.Node.id);
    }

    public void RequestSave() => _saveRequested = true;

    private void LateUpdate()
    {
        if (_saveRequested) SaveCheckpoint();
    }

    public void SaveCheckpoint()
    {
        _saveRequested = false;
        if (_currentRoom == null || _currentRoom.State == RoomState.Active ||
            player.GetComponent<PlayerHealth>().CurrentHealth <= 0 || player.TryGetComponent<DuelFighter>(out _)) return;

        Checkpoint.room = _currentRoom.Node.id;
        Checkpoint.position = player.position;
        Checkpoint.cleared = _rooms.Values.Where(r => r.State == RoomState.Cleared).Select(r => r.Node.id).ToArray();
        Checkpoint.CapturePlayer(GameManager.Instance, player.gameObject);
        Checkpoint.drops.Clear();
        foreach (var drop in _runtimeRoot.GetComponentsInChildren<GroundLoot>())
            if (drop.enabled) Checkpoint.drops.Add(drop.Data);
        Checkpoint.Write();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) SaveCheckpoint();
    }

    private void OnApplicationQuit() => SaveCheckpoint();

    private void ShowFirstRoomTutorial(Room room)
    {
        if (!FirstRoomTutorialGate.ShouldShow(CurrentFloor, room.Node.id, _tutorialShownForFloor))
            return;

        _tutorialShownForFloor = true;
        FirstRoomTutorial.Create(room, _runtimeRoot, FindFirstObjectByType<PauseMenu>());
    }

    private static Vector3 GridToWorld(Vector2Int gridPos) =>
        new Vector3(gridPos.x * 25f, gridPos.y * 16f, 0f);
}
