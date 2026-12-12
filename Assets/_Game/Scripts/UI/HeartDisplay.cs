using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class HeartDisplay : MonoBehaviour
{
    [SerializeField] private PlayerHealth health;
    [SerializeField] private GameObject heartPrefab;
    [SerializeField] private Sprite fullHeartSprite;
    [SerializeField] private Sprite halfHeartSprite;

    private readonly List<Image> _hearts = new();
    private RectTransform _rect;
    private Vector2 _origin;
    private Coroutine _shake;

    private void Awake()
    {
        _rect = GetComponent<RectTransform>();
        _origin = _rect.anchoredPosition;
    }

    private void OnEnable()
    {
        health.Changed += Refresh;
        health.OnDamageTaken += Shake;
        Refresh();
    }

    private void Start() => Refresh();

    private void OnDisable()
    {
        if (health != null)
        {
            health.Changed -= Refresh;
            health.OnDamageTaken -= Shake;
        }
        if (_shake != null) StopCoroutine(_shake);
        _rect.anchoredPosition = _origin;
    }

    private void Refresh()
    {
        int count = (health.MaxHealth + 1) / 2;
        while (_hearts.Count < count)
            _hearts.Add(Instantiate(heartPrefab, transform).GetComponent<Image>());

        for (int i = 0; i < _hearts.Count; i++)
        {
            int value = health.CurrentHealth - i * 2;
            var heart = _hearts[i];
            heart.gameObject.SetActive(i < count);
            heart.enabled = value > 0;
            heart.sprite = value >= 2 ? fullHeartSprite : halfHeartSprite;
        }
    }

    private void Shake()
    {
        if (_shake != null) StopCoroutine(_shake);
        _shake = StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        for (float time = 0f; time < 0.3f; time += Time.deltaTime)
        {
            _rect.anchoredPosition = _origin + Random.insideUnitCircle * 3f;
            yield return null;
        }
        _rect.anchoredPosition = _origin;
        _shake = null;
    }
}
