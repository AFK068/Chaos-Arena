using UnityEngine;
using ChaosArena.Shared;

public class ProximityLabel : MonoBehaviour
{
    [Tooltip("Stable localization key. The serialized English labelText remains the fallback for old/missing content.")]
    [SerializeField] private string contentKey;
    [SerializeField] private string labelText = "Item";
    [SerializeField] private Vector3 offset = new Vector3(0f, 0.6f, 0f);

    public string ContentKey => contentKey;
    public string LabelText =>
        string.IsNullOrWhiteSpace(contentKey) || !LocalizationCatalog.HasKey(contentKey)
            ? labelText
            : LocalizationService.GetText(contentKey);
    public Vector3 AnchorPosition { get; private set; }
    public string ItemName => LabelText.Split('\n')[0];
    public System.Func<string> Hint { get; set; }

    public void SetContent(string key, string fallback, float? height = null)
    {
        contentKey = key;
        labelText = fallback;
        if (height.HasValue) offset.y = height.Value;
    }

    private void Awake()
    {
        if (LabelUI.Instance == null)
        {
            var go = new GameObject("LabelUI");
            go.AddComponent<LabelUI>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent<PlayerWallet>(out _)) return;

        var origin = transform.position;
        if (TryGetComponent<ItemDrop>(out var drop))
            origin = drop.LandingPosition;
        else if (TryGetComponent<PickupFloat>(out var floating))
            origin = floating.Origin;

        AnchorPosition = origin + offset;
        LabelUI.Instance.Register(this);
    }

    private void OnDisable()
    {
        if (LabelUI.Instance != null) LabelUI.Instance.Unregister(this);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (LabelUI.Instance != null && other.TryGetComponent<PlayerWallet>(out _))
            LabelUI.Instance.Unregister(this);
    }
}
