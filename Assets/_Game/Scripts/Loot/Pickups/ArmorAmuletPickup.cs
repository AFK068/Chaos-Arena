using System.Collections;
using UnityEngine;

public class ArmorAmuletPickup : MonoBehaviour, IEquipmentEffect
{
    [SerializeField] private float shieldDuration = 5f;
    [SerializeField] private float auraYOffset = -0.3f;
    [SerializeField] private GameObject auraPrefab;

    public void OnPickup(GameObject player)
    {
        if (player.GetComponent<ArmorAmuletBuff>() != null) return;
        var buff = player.AddComponent<ArmorAmuletBuff>();
        buff.Init(shieldDuration, auraYOffset, auraPrefab);
    }

    public void OnDrop(GameObject player) => Destroy(player.GetComponent<ArmorAmuletBuff>());
}

public class ArmorAmuletBuff : MonoBehaviour
{
    private float _duration;

    private PlayerHealth _health;
    private GameObject _auraInstance;
    private Coroutine _shieldRoutine;

    public void Init(float duration, float auraYOffset, GameObject auraPrefab)
    {
        _duration = duration;
        _health = GetComponent<PlayerHealth>();
        _health.OnDamageTaken += OnDamageTaken;
        _health.OnShieldBroken += DeactivateShield;
        if (auraPrefab == null) return;
        _auraInstance = Instantiate(auraPrefab, transform);
        _auraInstance.transform.localPosition = Vector3.up * auraYOffset;
        _auraInstance.SetActive(false);
    }

    private void OnDestroy()
    {
        if (_auraInstance != null) Destroy(_auraInstance);
        if (_health == null) return;
        _health.RemoveShield();
        _health.OnDamageTaken -= OnDamageTaken;
        _health.OnShieldBroken -= DeactivateShield;
    }

    private void OnDamageTaken()
    {
        if (_shieldRoutine != null) StopCoroutine(_shieldRoutine);
        _shieldRoutine = StartCoroutine(ShieldRoutine());
    }

    private IEnumerator ShieldRoutine()
    {
        _health.GrantShield();
        if (_auraInstance != null) _auraInstance.SetActive(true);

        yield return new WaitForSeconds(_duration);

        _health.RemoveShield();
        if (_auraInstance != null) _auraInstance.SetActive(false);
    }

    private void DeactivateShield()
    {
        if (_shieldRoutine != null) { StopCoroutine(_shieldRoutine); _shieldRoutine = null; }
        if (_auraInstance != null) _auraInstance.SetActive(false);
    }
}
