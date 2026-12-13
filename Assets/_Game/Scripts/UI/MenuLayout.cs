using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public sealed class MenuLayout : MonoBehaviour
{
    [SerializeField] private MenuEdges entrance;
    private RectTransform _rect;
    private RectTransform _parent;
    private Vector2 _lastSize;
    private Vector3 _baseScale;

    private void Awake()
    {
        _rect = (RectTransform)transform;
        _parent = (RectTransform)_rect.parent;
        _baseScale = _rect.localScale;
    }

    private void OnEnable()
    {
        Fit();
        Canvas.preWillRenderCanvases += Fit;
    }

    private void OnDisable() => Canvas.preWillRenderCanvases -= Fit;

    private void Fit()
    {
        var size = _parent.rect.size;
        if (size == _lastSize || size.x <= 0f || size.y <= 0f) return;
        _lastSize = size;

        float factor = Mathf.Clamp(size.y / 1080f, 1f, 2f);
        if (entrance)
        {
            // In portrait, frame the left-hand arch that contains the logo and all four buttons.
            factor = size.x < size.y ? Mathf.Min(size.y / 1080f, 2.4f) : 1f;
            float offset = (_rect.rect.width * _baseScale.x * factor - size.x) * 0.5f;
            _rect.anchoredPosition = new Vector2(factor > 1f ? offset : 0f, 0f);
            entrance.SetVerticesDirty();
        }
        _rect.localScale = _baseScale * factor;
    }
}
