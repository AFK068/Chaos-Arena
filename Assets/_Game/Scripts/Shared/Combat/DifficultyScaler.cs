using UnityEngine;

namespace ChaosArena.Shared
{
    public static class DifficultyScaler
    {
        public static int ScaleHp(int health, int floor, bool isBoss) =>
            Scale(health, floor, isBoss ? 0.08f : 0.15f);

        public static int ScaleDamage(int damage, int floor, bool isBoss) =>
            Scale(damage, floor, isBoss ? 0.06f : 0.10f);

        private static int Scale(int value, int floor, float step)
        {
            float multiplier = 1f + Mathf.Max(0, floor - 1) * step;
            return Mathf.Max(1, Mathf.RoundToInt(value * multiplier));
        }
    }
}
