using UnityEngine;

public class ShardOfRagePickup : MonoBehaviour, IEquipmentEffect
{
    public void OnDrop(GameObject player) => Destroy(player.GetComponent<ShardOfRageBuff>());

    public void OnPickup(GameObject player)
    {
        if (player.GetComponent<ShardOfRageBuff>() != null) return;
        player.AddComponent<ShardOfRageBuff>();
    }
}

public class ShardOfRageBuff : MonoBehaviour
{
    private const int MaxStacks = 5;
    private const float StackBonusFactor = 1.05f;

    private int _stacks;
    public int Stacks => _stacks;

    public void Restore(int stacks)
    {
        for (int i = _stacks; i < Mathf.Min(stacks, MaxStacks); i++) OnKill();
    }
    private PlayerShoot _shoot;
    private PlayerHealth _health;

    private void Awake()
    {
        _shoot = GetComponent<PlayerShoot>();
        _health = GetComponent<PlayerHealth>();
        Room.EnemyKilled += OnKill;
        _health.OnDamageTaken += ResetStacks;
    }

    private void OnDestroy()
    {
        ResetStacks();
        Room.EnemyKilled -= OnKill;
        if (_health != null) _health.OnDamageTaken -= ResetStacks;
    }

    private void OnKill()
    {
        if (_stacks >= MaxStacks) return;
        _stacks++;
        _shoot?.ModifyFireRate(1f / StackBonusFactor);
    }

    private void ResetStacks()
    {
        if (_stacks == 0) return;
        _shoot?.ModifyFireRate(Mathf.Pow(StackBonusFactor, _stacks));
        _stacks = 0;
    }
}
