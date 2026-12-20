using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class GladiatorView : MonoBehaviour
{
    [System.Serializable]
    private struct Poses
    {
        public Sprite[] idle;
        public Sprite[] walk;
        public Sprite falling;
        public Sprite[] landing;
    }

    [SerializeField] private SpriteSheetAnimator body;
    [SerializeField] private Transform shadow;
    [SerializeField] private SpriteRenderer dust;
    [SerializeField] private Sprite[] dustFrames;
    [SerializeField] private Transform healthFill;
    [SerializeField] private Poses front, side, back;

    private SpriteRenderer _sprite;
    private PlayerHealth _health;
    private Vector3 _shadowSize;
    public bool IsLanding { get; private set; }

    private void Awake()
    {
        _sprite = body.GetComponent<SpriteRenderer>();
        _shadowSize = shadow.localScale;
        _health = GetComponent<PlayerHealth>();
        _health.Changed += RefreshHealth;
    }

    private void RefreshHealth()
    {
        float fraction = (float)_health.CurrentHealth / _health.MaxHealth;
        healthFill.parent.gameObject.SetActive(fraction < 1f);
        healthFill.localScale = new Vector3(fraction, 1f, 1f);
        healthFill.localPosition = Vector3.left * ((1f - fraction) * 0.5f);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        dust.sprite = null;
        if (!IsLanding) return;
        body.transform.localPosition = Vector3.zero;
        shadow.localScale = _shadowSize;
        FinishLanding(Face(Vector2.down));
    }

    private Poses Face(Vector2 direction)
    {
        bool sideways = Mathf.Abs(direction.x) > Mathf.Abs(direction.y);
        _sprite.flipX = sideways && direction.x < 0;
        return sideways ? side : direction.y > 0 ? back : front;
    }

    public void SetPose(Vector2 direction, bool moving)
    {
        if (IsLanding) return;
        var poses = Face(direction);
        body.PlayLoop(moving ? poses.walk : poses.idle, moving ? 9f : 2f);
    }

    public void Land(Vector2 direction)
    {
        if (!IsLanding) StartCoroutine(Descend(Face(direction)));
    }

    public void ShowItems(IReadOnlyCollection<GameObject> items, float duration)
    {
        float x = (1 - items.Count) * 0.55f;
        foreach (var item in items)
        {
            var icon = new GameObject(item.name).AddComponent<SpriteRenderer>();
            icon.sprite = item.GetComponent<SpriteRenderer>().sprite;
            icon.sortingOrder = 8;
            icon.transform.SetParent(transform, false);
            icon.transform.localPosition = new Vector3(x, 1.55f);
            var size = icon.sprite.bounds.size;
            icon.transform.localScale = Vector3.one / Mathf.Max(size.x, size.y);
            Destroy(icon.gameObject, duration);
            x += 1.1f;
        }
    }

    private IEnumerator Descend(Poses poses)
    {
        IsLanding = true;
        body.enabled = false;
        _sprite.sprite = poses.falling;
        const float duration = 0.48f;
        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            float t = time / duration;
            body.transform.localPosition = Vector3.up * (7f * (1f - t * t));
            shadow.localScale = _shadowSize * Mathf.Lerp(0.25f, 1f, t);
            yield return null;
        }

        body.transform.localPosition = Vector3.zero;
        shadow.localScale = _shadowSize;
        FloorManager.Instance?.CameraFollowRef?.Shake(0.13f, 0.08f);
        StartCoroutine(Puff());
        yield return SpriteSheetAnimator.PlayOnce(_sprite, poses.landing, 10f);
        FinishLanding(poses);
    }

    private void FinishLanding(Poses poses)
    {
        body.Play(poses.idle, 2f);
        body.enabled = true;
        IsLanding = false;
    }

    private IEnumerator Puff()
    {
        yield return SpriteSheetAnimator.PlayOnce(dust, dustFrames, 30f);
        dust.sprite = null;
    }
}
