using UnityEngine;
using UnityEngine.UI;

public class DashUI : MonoBehaviour
{
    [SerializeField] private Sprite fullChargeSprite;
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
            float alpha = i < ready ? 1f : 0.18f;
            if (i == ready) alpha += 0.42f * Mathf.Abs(Mathf.Sin(Time.time * 3f));
            _chargeImages[i].color = new Color(1f, 1f, 1f, alpha);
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
            rect.sizeDelta = new Vector2(54f, 21f);
            _chargeImages[i] = go.GetComponent<Image>();
            _chargeImages[i].raycastTarget = false;
            _chargeImages[i].preserveAspect = true;
            _chargeImages[i].sprite = fullChargeSprite;
        }
    }
}
