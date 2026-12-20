using System.Collections.Generic;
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
        GenerateFloor();

        if (FloorTransitionFX.Instance == null)
            new GameObject("FloorTransitionFX").AddComponent<FloorTransitionFX>();
        FloorTransitionFX.Instance.PlayFromBlack(CurrentFloor, null);
    }

    public void GenerateFloor()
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

        GameManager.Instance.GladiatorInventory.Roll(CurrentFloor, LootPool.Shared.Items);
        _nodes = generator.Generate(ActivePool, guaranteeChest: true);

        foreach (var node in _nodes)
        {
            node.data = node.type == RoomType.Boss
                ? _bosses.Next(ActivePool.bossRooms)
                : ActivePool.GetRandom(node.type);
            if (node.data?.roomPrefab == null)
            {
                Debug.LogWarning($"FloorManager: нет prefab для типа {node.type} на этаже {CurrentFloor}");
                continue;
            }

            var roomGO = Instantiate(node.data.roomPrefab, GridToWorld(node.gridPos), Quaternion.identity);
            var room = roomGO.GetComponent<Room>();
            room.Initialize(node);
            if (node.type == RoomType.Boss) BossRoom = room;
            _rooms[node.id] = room;
        }

        Physics2D.SyncTransforms();
        AstarPath.active.Scan();
        minimap.BuildMinimap(_nodes);

        var startRoom = _rooms[0];
        player.position = startRoom.Center;
        player.GetComponent<Rigidbody2D>().position = startRoom.Center;
        cameraFollow.SnapToRoom(startRoom.Center);
        EnterRoom(startRoom);
        ShowFirstRoomTutorial(startRoom);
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
        room.OnRoomEntered();
        minimap.RevealRoom(room.Node.id);
        minimap.SetCurrentRoom(room.Node.id);
    }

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
