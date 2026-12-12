using UnityEngine;

[CreateAssetMenu(menuName = "Chaos Arena/Room Data Pool")]
public class RoomDataPool : ScriptableObject
{
    public RoomData startRoom;
    public RoomData[] normalRooms;
    public RoomData[] challengeRooms;
    public RoomData[] gauntletRooms;
    public RoomData[] chestRooms;
    public RoomData[] shopRooms;
    public RoomData[] secretRooms;
    public RoomData[] bossRooms;
    public RoomData[] emptyRooms;

    public RoomData GetRandom(RoomType type)
    {
        if (type == RoomType.Start) return startRoom;
        var rooms = RoomsFor(type);
        return rooms is { Length: > 0 } ? rooms[Random.Range(0, rooms.Length)] : null;
    }

    public bool HasContent(RoomType type) =>
        type == RoomType.Start ? startRoom != null : RoomsFor(type) is { Length: > 0 };

    private RoomData[] RoomsFor(RoomType type) => type switch
    {
        RoomType.Normal => normalRooms,
        RoomType.Challenge => challengeRooms,
        RoomType.Gauntlet => gauntletRooms,
        RoomType.Chest => chestRooms,
        RoomType.Shop => shopRooms,
        RoomType.Secret => secretRooms,
        RoomType.Boss => bossRooms,
        RoomType.Empty => emptyRooms,
        _ => null
    };
}
