using UnityEngine;
using UnityEngine.UI;

public class DashUI : MonoBehaviour
{
    [SerializeField] private Sprite fullChargeSprite;
    [SerializeField] private Sprite emptyChargeSprite;
    [SerializeField] private Transform chargesContainer;

    private PlayerMovement _playerMovement;
    private Image[] _chargeImages;

    private void Start()
    {
        _playerMovement = FloorManager.Player.GetComponent<PlayerMovement>();
        BuildImages(_playerMovement.DashCharges);
    }

    private void Update()
    {
        int ready = _playerMovement.AvailableCharges;
        for (int i = 0; i < _chargeImages.Length; i++)
        {
            var image = _chargeImages[i];
            image.sprite = i < ready ? fullChargeSprite : emptyChargeSprite;
            var color = image.color;
            color.a = i == ready ? 0.4f + 0.6f * Mathf.Abs(Mathf.Sin(Time.time * 3f)) : 1f;
            image.color = color;
        }
    }

    private void BuildImages(int count)
    {
        _chargeImages = new Image[count];
        for (int i = 0; i < count; i++)
        {
            var go = new GameObject("DashCharge_" + i, typeof(Image));
            go.transform.SetParent(chargesContainer, false);
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(24f, 24f);
            _chargeImages[i] = go.GetComponent<Image>();
            _chargeImages[i].sprite = fullChargeSprite;
        }
    }
}
