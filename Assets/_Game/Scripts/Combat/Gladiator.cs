using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(GladiatorView), typeof(PlayerMovement), typeof(PlayerShoot))]
[RequireComponent(typeof(PlayerHealth), typeof(Rigidbody2D), typeof(CircleCollider2D))]
public sealed class Gladiator : MonoBehaviour
{
    private GladiatorView _view;
    private PlayerMovement _movement;
    private PlayerShoot _shoot;
    private EnemyHealth _target;
    private DuelFighter _duelist;
    private int _walls;
    private float _nextScan;
    private float _side = 1f;
    private float _nextPause;

    private void Awake()
    {
        _view = GetComponent<GladiatorView>();
        _movement = GetComponent<PlayerMovement>();
        _shoot = GetComponent<PlayerShoot>();
        _walls = LayerMask.GetMask("Walls");
        GetComponent<PlayerHealth>().OnPlayerDied += Leave;
    }

    public IEnumerator Arrive(Vector2 direction, IReadOnlyCollection<GameObject> items)
    {
        enabled = false;
        Physics2D.IgnoreCollision(GetComponent<Collider2D>(), FloorManager.Player.GetComponent<Collider2D>());
        _view.Land(direction);
        while (_view.IsLanding) yield return null;

        Equip(items);

        if (items.Count > 0)
        {
            _view.ShowItems(items, 0.95f);
            yield return new WaitForSeconds(0.5f);
        }
        enabled = true;
    }

    public void Equip(IEnumerable<GameObject> items)
    {
        foreach (var item in items)
            foreach (var effect in item.GetComponents<IPickupEffect>())
                effect.OnPickup(gameObject);
    }

    public void StandDown()
    {
        GetComponent<PlayerHealth>().OnPlayerDied -= Leave;
        enabled = false;
        _movement.SetLocked(true);
        _shoot.CeaseFire();
        _view.SetPose(Vector2.down, false);
    }

    public void Duel(DuelFighter fighter)
    {
        _duelist = fighter;
        _nextPause = Time.time + 0.9f;
        enabled = true;
    }

    public void Leave()
    {
        SpawnEffect.Play(transform.position);
        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        Vector2 position = transform.position;
        if (_duelist != null)
        {
            if (!_duelist.CanAct) return;
            Vector2 delta = _duelist.Rival.Position - position;
            _duelist.TryAutoCast(delta.magnitude);
            Fight(position, delta);
            return;
        }
        if (Time.time >= _nextScan || _target == null || !_target.IsAlive)
        {
            _nextScan = Time.time + 0.12f;
            _target = FindTarget(position);
        }

        if (_target == null)
        {
            _movement.ClearMoveInput();
            _shoot.SetAimDirection(Vector2.zero);
            return;
        }

        Fight(position, (Vector2)_target.transform.position - position);
    }

    private void Fight(Vector2 position, Vector2 offset)
    {
        Vector2 aim = offset.normalized;
        _shoot.SetAimDirection(aim);
        bool holding = false;
        if (_duelist != null)
        {
            // Между перебежками у героя есть время прицелиться.
            if (Time.time >= _nextPause + 1f)
            {
                _nextPause = Time.time + 1.4f;
                _side = -_side;
            }
            holding = _duelist.Healing ||
                      (Time.time >= _nextPause && !_duelist.WantsMelee && offset.magnitude > 2.5f);
        }
        _view.SetPose(aim, !holding);
        if (holding) _movement.ClearMoveInput();
        else Move(position, aim, offset.magnitude);
    }

    private EnemyHealth FindTarget(Vector2 position)
    {
        EnemyHealth target = null;
        float best = float.PositiveInfinity;
        foreach (var enemy in EnemyHealth.ActiveEnemies)
        {
            Vector2 point = enemy.transform.position;
            // При прочих равных атакуем прислужника, пока он не добрался до героя.
            float score = Vector2.Distance(position, point) + (enemy.IsBoss ? 1.5f : 0f);
            if (score >= best || Physics2D.Linecast(position, point, _walls)) continue;
            best = score;
            target = enemy;
        }
        return target;
    }

    private void Move(Vector2 position, Vector2 aim, float distance)
    {
        Vector2 side = Vector2.Perpendicular(aim) * _side;
        if (Blocked(side, 1.2f))
        {
            _side = -_side;
            side = -side;
        }

        bool closing = _duelist != null && _duelist.WantsMelee;
        if (!closing && distance < 2.5f && _movement.AvailableCharges > 0 && !Blocked(side, 2.6f))
            _movement.TryDash(side);

        float approach = Mathf.Clamp(distance - (closing ? 1.55f : 4.8f), -1f, 1f);
        Vector2 move = aim * approach + side * 0.55f;
        Vector2 away = position - (Vector2)FloorManager.Player.position;
        if (_duelist == null && away.sqrMagnitude < 2.25f) move += away.normalized;
        _movement.SetMoveInput(Blocked(move, 0.55f) ? side : move);

        bool Blocked(Vector2 direction, float length) =>
            Physics2D.CircleCast(position, 0.4f, direction, length, _walls);
    }
}
