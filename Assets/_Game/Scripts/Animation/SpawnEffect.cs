using UnityEngine;

public static class SpawnEffect
{
    private static SpriteSheetAnimator _prefab;

    public static float Play(Vector3 position, float scale = 1.5f)
    {
        if (_prefab == null)
            _prefab = Resources.Load<GameObject>("Effects/SpawnEffect")?.GetComponent<SpriteSheetAnimator>();
        if (_prefab == null) return 0f;

        var effect = Object.Instantiate(_prefab, position, Quaternion.identity, FloorManager.RuntimeRoot);
        effect.transform.localScale = Vector3.one * scale;
        return effect.AnimationDuration;
    }
}
