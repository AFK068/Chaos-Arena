using System.Collections;
using UnityEngine;

public class SpriteSheetAnimator : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float fps = 12f;
    [SerializeField] private bool autoResizeCollider = false;
    [SerializeField] private bool destroyAfterPlay = false;

    public int FrameCount => frames != null ? frames.Length : 0;
    public float AnimationDuration => (fps > 0f && FrameCount > 0) ? FrameCount / fps : 0f;

    private SpriteRenderer _renderer;
    private BoxCollider2D _boxCollider;
    private CircleCollider2D _circleCollider;
    private float _timer;
    private int _currentFrame;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _boxCollider = GetComponent<BoxCollider2D>();
        _circleCollider = GetComponent<CircleCollider2D>();

        if (FrameCount > 0) ShowFrame(0);
    }

    public static IEnumerator PlayOnce(SpriteRenderer renderer, Sprite[] sprites, float frameRate)
    {
        if (renderer == null || sprites == null) yield break;
        var interval = new WaitForSeconds(1f / Mathf.Max(frameRate, 0.01f));
        foreach (var sprite in sprites)
        {
            renderer.sprite = sprite;
            yield return interval;
        }
    }

    public void PlayLoop(Sprite[] sprites, float frameRate)
    {
        if (sprites == frames || sprites == null || sprites.Length == 0) return;
        Play(sprites, frameRate);
    }

    public void Play(Sprite[] sprites, float frameRate)
    {
        frames = sprites;
        fps = frameRate;
        _timer = 0f;
        ShowFrame(0);
    }

    private void ShowFrame(int index)
    {
        _currentFrame = index;
        _renderer.sprite = FrameCount > 0 ? frames[index] : null;
        if (autoResizeCollider) UpdateCollider(_renderer.sprite);
    }

    private void Update()
    {
        if (frames == null || frames.Length == 0 || fps <= 0f)
            return;

        _timer += Time.deltaTime;

        if (_timer >= 1f / fps)
        {
            _timer -= 1f / fps;
            int next = _currentFrame + 1;
            if (next >= frames.Length)
            {
                if (destroyAfterPlay) { Destroy(gameObject); return; }
                next = 0;
            }
            ShowFrame(next);
        }
    }

    private void UpdateCollider(Sprite sprite)
    {
        if (sprite == null) return;

        var size = sprite.bounds.size;

        if (_boxCollider != null)
        {
            _boxCollider.size = new Vector2(size.x, size.y);
        }

        if (_circleCollider != null)
        {
            _circleCollider.radius = Mathf.Max(size.x, size.y) / 2f;
        }
    }
}
