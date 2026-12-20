using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BossMotor), typeof(ContactDamage))]
public sealed class ExperimentZ10Boss : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] private Sprite[] moveFrames;
    [SerializeField] private Sprite[] attack1Frames;
    [SerializeField] private Sprite[] attack2Frames;
    [SerializeField] private float moveFps = 8f;
    [SerializeField] private float attack1Fps = 10f;
    [SerializeField] private float attack2Fps = 10f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float meleeRange = 3f;
    [SerializeField] private float meleeSpeed = 6f;

    [Header("Dash Attack")]
    [SerializeField] private float dashSpeed = 16f;
    [SerializeField] private float dashDuration = 0.8f;
    [SerializeField] private float dashMaxDistance = 7f;
    [SerializeField] private float dashTriggerRange = 6f;
    [SerializeField] private float dashInterval = 6f;

    [Header("Contact Damage")]
    [SerializeField] private float contactTouchDistance = 0.1f;
    [SerializeField] private float meleeAttemptCooldown = 1.2f;

    private BossMotor _motor;
    private ContactDamage _contact;
    private Collider2D _body;
    private Collider2D _player;
    private float _meleeUntil;
    private float _nextMelee;
    private float _nextDash;

    private IEnumerator Start()
    {
        _motor = GetComponent<BossMotor>();
        _contact = GetComponent<ContactDamage>();
        _body = GetComponent<Collider2D>();
        while (FloorManager.Player != null)
        {
            var target = FloorManager.ClosestFighter(transform.position);
            if (_player == null || _player.transform != target)
                _player = target.GetComponent<Collider2D>();
            float distance = _body.Distance(_player).distance;
            if (!_contact.CoolingDown && Time.time >= _meleeUntil)
            {
                if (distance <= meleeRange && Time.time >= _nextMelee)
                {
                    _motor.Animation.PlayLoop(attack1Frames, attack1Fps);
                    _meleeUntil = Time.time + _motor.Animation.AnimationDuration;
                    _nextMelee = Time.time + meleeAttemptCooldown;
                }
                else if (distance > meleeRange && distance <= dashTriggerRange && Time.time >= _nextDash)
                {
                    yield return DashAttack();
                    _nextDash = Time.time + dashInterval;
                    continue;
                }
            }

            bool attacking = Time.time < _meleeUntil;
            if (!attacking) _motor.Animation.PlayLoop(moveFrames, moveFps);
            if (distance <= contactTouchDistance)
            {
                _motor.Stop();
                if (attacking) _contact.TryHit(_player);
            }
            else
            {
                _motor.MoveTo(_player.bounds.center, attacking ? meleeSpeed : moveSpeed);
            }
            yield return null;
        }
    }

    private IEnumerator DashAttack()
    {
        _motor.Stop();
        _motor.Animation.PlayLoop(attack2Frames, attack2Fps);
        yield return new WaitForSeconds(_motor.Animation.AnimationDuration);
        if (_player == null) yield break;

        Vector2 direction = _player.transform.position - transform.position;
        yield return _motor.Dash(direction, dashSpeed, dashDuration, dashMaxDistance);
    }
}
