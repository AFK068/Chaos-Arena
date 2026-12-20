using ChaosArena.Shared;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerHealth), typeof(PlayerMovement), typeof(PlayerShoot))]
public sealed class DuelFighter : MonoBehaviour, IDamageable
{
    public DuelFighter Rival { get; private set; }
    public BossMove Move { get; private set; }
    public PlayerHealth Health { get; private set; }
    public PlayerMovement Movement { get; private set; }
    public Vector2 Position => _body.position;
    public bool Fighting { get; private set; }
    public bool CanAct => Fighting && Time.timeScale > 0f && Time.time >= _stunUntil;
    public float Cooldown => Mathf.Max(0f, _readyAt - Time.time);
    public bool WantsMelee => Cooldown < 0.6f && Move.key == "boss.move.TwinSlash";
    public bool Healing => Move.key == "boss.move.HealingSeal" && Cooldown > DuelMoves.Recharge(Move.key) - 1.1f;

    private Rigidbody2D _body;
    private PlayerShoot _gun;
    private bool _human;
    private float _readyAt, _stunUntil;
    private DamageOverTime _burn, _poison;

    public void Prepare(DuelFighter rival, BossMove move, Vector2 start)
    {
        Rival = rival;
        Move = move;
        _human = CompareTag("Player");
        Health = GetComponent<PlayerHealth>();
        Movement = GetComponent<PlayerMovement>();
        _gun = GetComponent<PlayerShoot>();
        _body = GetComponent<Rigidbody2D>();
        _gun.CeaseFire();
        _gun.Rival = rival;
        Vector2 facing = _human ? Vector2.right : Vector2.left;
        Movement.SetFacingDirection(facing);
        Movement.SetLocked(true);
        Movement.RefillDashCharges();
        Health.PrepareForDuel();
        Warp(start);
        if (TryGetComponent<GladiatorView>(out var view)) view.SetPose(facing, false);
        SpawnEffect.Play(start);
    }

    public void Warp(Vector2 point)
    {
        transform.position = point;
        _body.position = point;
    }

    public void Begin()
    {
        Fighting = true;
        Movement.SetLocked(false);
        _gun.enabled = true;
        _readyAt = Time.time + (_human ? 0f : 1.1f);
    }

    public void Stop()
    {
        Fighting = false;
        StopAllCoroutines();
        _gun.CeaseFire();
        Movement.SetLocked(true);
    }

    public void ReturnToRun()
    {
        _gun.Rival = null;
        _gun.enabled = true;
        Movement.Slow(1f, 0f);
        Movement.RefillDashCharges();
        Movement.SetLocked(false);
        Health.FinishDuel();
        if (TryGetComponent<RageEffect>(out var rage)) rage.enabled = false;
        if (TryGetComponent<MobileControlsController>(out var touch)) touch.BindDuel(null);
        Destroy(this);
    }

    private void Update()
    {
        if (!Fighting || Time.timeScale == 0f) return;
        Health.TakeDamage(_burn.Tick(Time.time) + _poison.Tick(Time.time));
        if (!CanAct) return;
        if (_stunUntil > 0f)
        {
            _stunUntil = 0f;
            Movement.SetLocked(false);
            _gun.enabled = true;
        }
        if (_human && (Keyboard.current?.qKey.wasPressedThisFrame == true ||
                       Gamepad.current?.leftShoulder.wasPressedThisFrame == true))
            TryCast();
    }

    public void TryAutoCast(float distance)
    {
        if (Cooldown > 0f) return;
        bool useful = Move.key switch
        {
            "boss.move.TwinSlash" => distance < 2.45f,
            "boss.move.HealingSeal" => Health.CurrentHealth < Health.MaxHealth,
            "boss.move.FireRing" => distance < 5f,
            "boss.move.Charge" or "boss.move.Lunge" or "boss.move.LightDash" => distance < 5.6f,
            _ => true
        };
        if (useful) TryCast();
    }

    public void TryCast()
    {
        if (!CanAct || Movement.IsDashing || Cooldown > 0f) return;
        _readyAt = Time.time + DuelMoves.Recharge(Move.key);
        AudioManager.Instance?.PlaySfx(SfxCue.Cast);
        StartCoroutine(DuelMoves.Cast(this));
    }

    public bool Hit(int damage)
    {
        if (!Fighting || Time.timeScale == 0f) return false;
        int previous = Health.CurrentHealth;
        Health.TakeDamage(damage);
        return Fighting && Health.CurrentHealth < previous;
    }

    public void ApplyHit(HitData hit)
    {
        if (!Hit(hit.Damage)) return;
        switch (hit.DebuffType)
        {
            case DebuffType.Burn:
                _burn.Apply(Time.time, hit.DebuffDuration, hit.DebuffPower, hit.DebuffTickInterval);
                break;
            case DebuffType.Poison:
                _poison.Apply(Time.time, hit.DebuffDuration, hit.DebuffPower, hit.DebuffTickInterval);
                break;
            case DebuffType.Frozen:
                Movement.Slow(0.3f, hit.DebuffDuration);
                break;
        }
        if (hit.DebuffEffectPrefab != null)
        {
            var effect = Instantiate(hit.DebuffEffectPrefab, transform);
            Destroy(effect, hit.DebuffDuration);
        }
    }

    public void Stun(float seconds)
    {
        _stunUntil = Time.time + seconds;
        Movement.SetLocked(true);
        _gun.enabled = false;
    }
}
