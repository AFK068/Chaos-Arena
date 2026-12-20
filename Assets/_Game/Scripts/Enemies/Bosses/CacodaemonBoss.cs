using UnityEngine;

[RequireComponent(typeof(BossMotor), typeof(ContactDamage), typeof(BossTrapSpawner))]
public sealed class CacodaemonBoss : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] private Sprite[] idleFrames;
    [SerializeField] private Sprite[] runFrames;
    [SerializeField] private Sprite[] tiredFrames;
    [SerializeField] private float idleFps = 8f;
    [SerializeField] private float runFps = 8f;
    [SerializeField] private float tiredFps = 8f;

    [Header("Movement")]
    [SerializeField] private float wanderSpeed = 2f;
    [SerializeField] private float chaseSpeed = 4f;
    [SerializeField] private float followStartDistance = 0.6f;
    [SerializeField] private float followStopDistance = 0.25f;

    [Header("Phases")]
    [SerializeField] private int enrageDamageThreshold = 10;
    [SerializeField] private float enrageDuration = 10f;
    [SerializeField] private float tiredDuration = 8f;

    [Header("Summons")]
    [SerializeField] private GameObject[] commonMobPrefabs;
    [SerializeField] private float summonRadius = 2.5f;
    [SerializeField] private float summonInterval = 3f;
    [SerializeField] private float tiredSummonInterval = 1f;

    private enum Phase { Wander, Enrage, Tired }

    private BossMotor _motor;
    private BossTrapSpawner _traps;
    private EnemyHealth _health;
    private Phase _phase;
    private int _damage;
    private bool _following;
    private float _phaseUntil;
    private float _nextSummon;

    private void Awake()
    {
        _motor = GetComponent<BossMotor>();
        _traps = GetComponent<BossTrapSpawner>();
        _health = GetComponent<EnemyHealth>();
    }

    private void OnEnable() => _health.Hit += OnHit;
    private void OnDisable() => _health.Hit -= OnHit;

    private void Start()
    {
        _traps.enabled = false;
        _nextSummon = Time.time + summonInterval;
        _motor.Animation.PlayLoop(idleFrames, idleFps);
    }

    private void OnHit(int amount)
    {
        _damage += amount;
        if (_phase != Phase.Wander || _damage < enrageDamageThreshold) return;

        _phase = Phase.Enrage;
        _phaseUntil = Time.time + enrageDuration;
        _motor.Animation.PlayLoop(runFrames, runFps);
    }

    private void Update()
    {
        if (_phase == Phase.Enrage && Time.time >= _phaseUntil)
        {
            _phase = Phase.Tired;
            _phaseUntil = Time.time + tiredDuration;
            _damage = 0;
            _motor.Stop();
            _motor.Animation.PlayLoop(tiredFrames, tiredFps);
            _traps.enabled = true;
        }
        else if (_phase == Phase.Tired && Time.time >= _phaseUntil)
        {
            _phase = Phase.Wander;
            _traps.enabled = false;
            _traps.Clear();
            _motor.Animation.PlayLoop(idleFrames, idleFps);
        }

        if (Time.time >= _nextSummon)
        {
            _nextSummon = Time.time + (_phase == Phase.Tired ? tiredSummonInterval : summonInterval);
            Summon();
        }

        var player = FloorManager.ClosestFighter(transform.position);
        if (_phase == Phase.Tired || player == null) return;
        if (_phase == Phase.Enrage)
        {
            _motor.MoveTo(player.position, chaseSpeed);
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);
        _following = _following ? distance > followStopDistance : distance >= followStartDistance;
        if (_following) _motor.MoveTo(player.position, wanderSpeed);
        else _motor.Stop();
    }

    private void Summon()
    {
        if (commonMobPrefabs == null || commonMobPrefabs.Length == 0) return;
        var prefab = commonMobPrefabs[Random.Range(0, commonMobPrefabs.Length)];
        if (prefab == null || !EnemyAI.TryPatrolPoint(transform.position, summonRadius, out var point)) return;

        if (Physics2D.Linecast(transform.position, point, LayerMask.GetMask("Walls"))) return;
        SpawnEffect.Play(point);
        var mob = Instantiate(prefab, point, Quaternion.identity, FloorManager.RuntimeRoot);
        FloorManager.CurrentRoom?.RegisterSummon(mob.GetComponent<EnemyHealth>());
    }
}
