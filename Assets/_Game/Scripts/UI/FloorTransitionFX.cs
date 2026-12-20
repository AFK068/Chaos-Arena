using System.Collections;
using ChaosArena.Shared;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FloorTransitionFX : MonoBehaviour
{
    public static FloorTransitionFX Instance { get; private set; }
    public bool IsPlaying => _canvasGroup != null && _canvasGroup.blocksRaycasts;

    [Header("Monster (left)")]
    [SerializeField] private Sprite[] monsterFrames;
    [SerializeField] private Vector2 monsterSize = new Vector2(100f, 100f);

    [Header("Player (right)")]
    [SerializeField] private Sprite[] playerFrames;
    [SerializeField] private Vector2 playerSize = new Vector2(100f, 100f);

    [Header("Animation")]
    [SerializeField] private float fps = 8f;
    [SerializeField, Min(FloorTransitionTiming.MinimumRunDuration)] private float runDuration = FloorTransitionTiming.DefaultRunDuration;
    [SerializeField, Range(0.1f, 1f)] private float travelWidthFraction = FloorTransitionTiming.DefaultTravelWidthFraction;
    [SerializeField, Min(0f)] private float labelHoldDuration = FloorTransitionTiming.DefaultLabelHoldDuration;
    [SerializeField] private float spacing = 334f;

    [Header("Text")]
    [SerializeField] private TMP_FontAsset font;
    [SerializeField] private Color textColor = Color.white;
    [SerializeField] private float fontSize = 52f;

    [Header("Timing")]
    [SerializeField] private float fadeDuration = 0.15f;

    private CanvasGroup _canvasGroup;
    private Image _monster;
    private Image _player;
    private TextMeshProUGUI _label;
    private RectTransform _canvasRect;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        Build();
    }

    private void Build()
    {
        MessageOverlay.CreateCanvas(gameObject, 200);
        gameObject.AddComponent<GraphicRaycaster>();

        _canvasRect = GetComponent<RectTransform>();

        _canvasGroup = gameObject.AddComponent<CanvasGroup>();
        _canvasGroup.alpha = 0f;
        _canvasGroup.blocksRaycasts = false;

        var bg = new GameObject("BG").AddComponent<Image>();
        bg.transform.SetParent(transform, false);
        bg.color = Color.black;
        var bgRect = bg.rectTransform;
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = bgRect.offsetMax = Vector2.zero;

        _monster = MakeImage("Monster", monsterSize);
        _player = MakeImage("Player", playerSize);

        _label = new GameObject("Label").AddComponent<TextMeshProUGUI>();
        _label.transform.SetParent(transform, false);
        _label.fontSize = _label.fontSizeMax = fontSize;
        _label.enableAutoSizing = true;
        _label.fontSizeMin = fontSize * 0.5f;
        _label.textWrappingMode = TextWrappingModes.NoWrap;
        _label.color = textColor;
        _label.alignment = TextAlignmentOptions.Center;
        var canonicalFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/Press Start 2P Font");
        if (canonicalFont != null)
            _label.font = canonicalFont;
        else if (font != null)
            _label.font = font;
        else
            Debug.LogError("Press Start 2P Font is missing from Resources.", this);
        var labelRect = _label.rectTransform;
        labelRect.sizeDelta = new Vector2(520f, 96f);
        labelRect.anchoredPosition = new Vector2(-9999f, 0f);
    }

    private Image MakeImage(string name, Vector2 size)
    {
        var img = new GameObject(name).AddComponent<Image>();
        img.transform.SetParent(transform, false);
        img.preserveAspect = true;
        img.color = Color.clear;
        img.rectTransform.sizeDelta = size;
        return img;
    }

    public void Play(int floor, System.Action onMidpoint, System.Action onComplete = null)
    {
        StartCoroutine(Routine(floor, onMidpoint, true, onComplete));
    }

    public void PlayFromBlack(int floor, System.Action onMidpoint)
    {
        _canvasGroup.alpha = 1f;
        _canvasGroup.blocksRaycasts = true;
        StartCoroutine(Routine(floor, onMidpoint, fadeIn: false));
    }

    private IEnumerator Routine(int floor, System.Action onMidpoint, bool fadeIn, System.Action onComplete = null)
    {
        _monster.rectTransform.anchoredPosition = new Vector2(-9999f, 0f);
        _player.rectTransform.anchoredPosition = new Vector2(-9999f, 0f);
        _label.rectTransform.anchoredPosition = new Vector2(-9999f, 0f);
        _label.text = LocalizationService.FormatText(LocalizationCatalog.FloorFormat, floor);
        _label.color = textColor;
        _canvasGroup.blocksRaycasts = true;

        if (fadeIn) yield return Fade(0f, 1f);
        onMidpoint?.Invoke();

        SetSprite(_monster, monsterFrames, 0);
        SetSprite(_player, playerFrames, 0);

        float frameTimer = 0f;
        int frameIndex = 0;
        float elapsed = 0f;
        float safeRunDuration = FloorTransitionTiming.ClampRunDuration(runDuration);

        while (elapsed < safeRunDuration)
        {
            elapsed = Mathf.Min(elapsed + Time.deltaTime, safeRunDuration);
            float endpoint = FloorTransitionTiming.GetCentralTravelEndpoint(_canvasRect.rect.width * 0.5f, travelWidthFraction);
            float x = FloorTransitionTiming.GetCenterHoldPosition(
                -endpoint,
                endpoint,
                elapsed,
                safeRunDuration,
                labelHoldDuration);

            // [monster] [-spacing] [label] [+spacing] [player]
            _monster.rectTransform.anchoredPosition = new Vector2(x - spacing, 0f);
            _label.rectTransform.anchoredPosition = new Vector2(x, 0f);
            _player.rectTransform.anchoredPosition = new Vector2(x + spacing, 0f);

            frameTimer += Time.deltaTime;
            if (frameTimer >= 1f / Mathf.Max(fps, 0.01f))
            {
                frameTimer = 0f;
                frameIndex++;
                SetSprite(_monster, monsterFrames, frameIndex);
                SetSprite(_player, playerFrames, frameIndex);
            }

            yield return null;
        }

        yield return Fade(1f, 0f);
        _canvasGroup.blocksRaycasts = false;
        onComplete?.Invoke();
    }

    private void SetSprite(Image img, Sprite[] frames, int index)
    {
        if (frames == null || frames.Length == 0) return;
        img.sprite = frames[index % frames.Length];
        img.color = Color.white;
    }

    private IEnumerator Fade(float from, float to)
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            _canvasGroup.alpha = Mathf.Lerp(from, to, t / fadeDuration);
            yield return null;
        }
        _canvasGroup.alpha = to;
    }
}
