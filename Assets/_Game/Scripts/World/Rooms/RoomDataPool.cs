using System.Collections.Generic;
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

public sealed class BossRotation
{
    private readonly List<RoomData> _seen = new();
    public string[] History => _seen.ConvertAll(boss => boss.name).ToArray();

    public RoomData Restore(RoomData[] bosses, string[] history)
    {
        _seen.Clear();
        foreach (string id in history)
        {
            var boss = System.Array.Find(bosses, candidate => candidate.name == id);
            if (boss == null || _seen.Contains(boss)) return null;
            _seen.Add(boss);
        }
        return _seen.Count == 0 ? null : _seen[^1];
    }

    public RoomData Next(RoomData[] bosses)
    {
        if (bosses == null || bosses.Length == 0) return null;
        var choices = new List<RoomData>(bosses);
        choices.RemoveAll(_seen.Contains);
        if (choices.Count == 0)
        {
            var last = _seen[^1];
            _seen.Clear();
            choices.AddRange(bosses);
            if (choices.Count > 1) choices.Remove(last);
        }
        var next = choices[Random.Range(0, choices.Count)];
        _seen.Add(next);
        return next;
    }
}
