using UnityEngine;

public enum DuelResult { None, Victory, Defeat }

public class RunStats
{
    public DuelResult Result;
    public int Floor;
    public int Coins;
    public int Kills;
    public float StartTime;

    private float _finalDuration = -1f;

    public float Duration => _finalDuration >= 0f ? _finalDuration : Time.time - StartTime;

    public void Reset(int floor = 1, int kills = 0, float elapsed = 0)
    {
        Result = DuelResult.None;
        Floor = floor;
        Coins = 0;
        Kills = kills;
        StartTime = Time.time - elapsed;
        _finalDuration = -1f;
    }

    public void StopTimer()
    {
        if (_finalDuration < 0f) _finalDuration = Time.time - StartTime;
    }
}
