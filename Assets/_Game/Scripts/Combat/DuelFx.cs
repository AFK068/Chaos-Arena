using UnityEngine;

public sealed class DuelFx : ScriptableObject
{
    public Sprite[] imp, pillar, impact, portal, tentacle, flame;
    public Material stroke;

    public Transform Play(Sprite[] frames, Vector2 position, float height, float seconds, bool loop = false)
    {
        var go = new GameObject("Duel effect");
        go.transform.SetParent(FloorManager.RuntimeRoot, false);
        go.transform.position = position;
        float max = 0f;
        foreach (var sprite in frames) max = Mathf.Max(max, sprite.bounds.size.y);
        go.transform.localScale = Vector3.one * (height / max);
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sortingOrder = 3;
        go.AddComponent<SpriteSheetAnimator>().Play(frames, loop ? 9f : frames.Length / seconds);
        Destroy(go, seconds);
        return go.transform;
    }

    public LineRenderer Stroke(Color color, float width, float seconds)
    {
        var go = new GameObject("Duel marker");
        go.transform.SetParent(FloorManager.RuntimeRoot, false);
        var line = go.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.sharedMaterial = stroke;
        line.startColor = line.endColor = color;
        line.startWidth = line.endWidth = width;
        line.sortingOrder = -1;
        Destroy(go, seconds);
        return line;
    }

    public LineRenderer Ring(Vector2 center, float radius, Color color, float seconds)
    {
        var ring = Stroke(color, 0.075f, seconds);
        ring.loop = true;
        Arc(ring, center, radius, 0f, 360f);
        return ring;
    }

    public static void Arc(LineRenderer line, Vector2 center, float radius, float angle, float span)
    {
        line.positionCount = 40;
        for (int i = 0; i < line.positionCount; i++)
        {
            float t = (angle + span * (i / 39f - 0.5f)) * Mathf.Deg2Rad;
            line.SetPosition(i, center + radius * new Vector2(Mathf.Cos(t), Mathf.Sin(t)));
        }
    }
}
