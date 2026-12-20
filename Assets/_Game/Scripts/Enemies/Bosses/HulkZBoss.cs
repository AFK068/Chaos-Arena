using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BossMotor), typeof(ContactDamage), typeof(BossTrapSpawner))]
public sealed class HulkZBoss : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] private Sprite[] idleFrames;
    [SerializeField] private Sprite[] walkFrames;
    [SerializeField] private Sprite[] attackFrames;
    [SerializeField] private float idleFps = 8f;
    [SerializeField] private float walkFps = 8f;
    [SerializeField] private float attackFps = 10f;

    [Header("Movement")]
    [SerializeField] private float wanderSpeed = 2f;
    [SerializeField] private float chargeSpeed = 18f;
    [SerializeField] private float chargeWindupDuration = 0.5f;
    [SerializeField] private float chargeDuration = 1.2f;
    [SerializeField] private float chargeMaxDistance = 8f;
    [SerializeField] private float chargeInterval = 5f;
    [SerializeField] private float followStopDistance = 0.3f;

    private ContactDamage _contact;
    private BossMotor _motor;
    private BossTrapSpawner _traps;
    private float _attackUntil;

    private void Awake()
    {
        _motor = GetComponent<BossMotor>();
        _contact = GetComponent<ContactDamage>();
        _traps = GetComponent<BossTrapSpawner>();
    }

    private void OnEnable() => _contact.HitPlayer += PlayAttack;
    private void OnDisable() => _contact.HitPlayer -= PlayAttack;

    private void PlayAttack()
    {
        _motor.Animation.PlayLoop(attackFrames, attackFps);
        _attackUntil = Time.time + _motor.Animation.AnimationDuration;
    }

    private IEnumerator Start()
    {
        while (true)
        {
            _traps.enabled = true;
            float chargeAt = Time.time + chargeInterval;
            while (Time.time < chargeAt || FloorManager.Player == null)
            {
                var target = FloorManager.ClosestFighter(transform.position);
                if (target != null) Follow(target.position);
                yield return null;
            }

            // Направление фиксируется до замаха, чтобы игрок успел увернуться.
            _traps.enabled = false;
            _motor.Stop();
            Vector2 direction = FloorManager.ClosestFighter(transform.position).position - transform.position;
            _motor.Face(direction.x);
            PlayAttack();
            yield return new WaitForSeconds(chargeWindupDuration);
            yield return _motor.Dash(direction, chargeSpeed, chargeDuration, chargeMaxDistance);
        }
    }

    private void Follow(Vector3 target)
    {
        bool walking = Vector2.Distance(transform.position, target) > followStopDistance;
        if (Time.time >= _attackUntil)
        {
            if (walking) _motor.Animation.PlayLoop(walkFrames, walkFps);
            else _motor.Animation.PlayLoop(idleFrames, idleFps);
        }

        if (walking) _motor.MoveTo(target, wanderSpeed);
        else _motor.Stop();
    }
}
