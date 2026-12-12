using System.Collections;
using UnityEngine;

public sealed class Door : MonoBehaviour
{
    [SerializeField] private Collider2D wallCollider;
    [SerializeField] private Collider2D passTrigger;
    [SerializeField] private SpriteRenderer bars;
    [SerializeField] private SpriteMask aperture;

    private Direction _direction;
    private int _targetId;
    private Vector3 _closedPosition;
    private Vector3 _slide;
    private float _openness;

    public void Initialize(Direction direction, int targetId)
    {
        _direction = direction;
        _targetId = targetId;
        _closedPosition = bars.transform.localPosition;
        Vector2 size = bars.sprite.rect.size / bars.sprite.pixelsPerUnit;
        _slide = direction is Direction.East or Direction.West
            ? Vector3.left * (size.x * bars.transform.localScale.x)
            : Vector3.up * (size.y * bars.transform.localScale.y);

        SetPassable(false);
        SetOpenness(1f);
    }

    public void SetLocked(bool locked)
    {
        StopAllCoroutines();
        float target = locked ? 0f : 1f;
        SetPassable(!locked && _openness == 1f);
        if (_openness != target)
            StartCoroutine(Slide(target));
    }

    private IEnumerator Slide(float target)
    {
        bool closing = target == 0f;
        // Let the camera reach the doorway before dropping the grate.
        if (closing) yield return new WaitForSeconds(0.23f);

        float start = _openness;
        float duration = (closing ? 0.30f : 0.40f) * Mathf.Abs(target - start);
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
        {
            SetOpenness(Mathf.SmoothStep(start, target, elapsed / duration));
            yield return null;
        }

        SetOpenness(target);
        if (!closing) SetPassable(true);
    }

    private void SetOpenness(float value)
    {
        _openness = value;
        bars.transform.localPosition = _closedPosition + _slide * value;
        bars.enabled = aperture.enabled = value < 1f;
    }

    private void SetPassable(bool passable)
    {
        wallCollider.enabled = !passable;
        passTrigger.enabled = passable;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (passTrigger.enabled && other.CompareTag("Player"))
            FloorManager.Instance.TransitionToRoom(_targetId, _direction);
    }
}
