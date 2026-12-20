using UnityEngine;

public sealed class Colosseum : MonoBehaviour
{
    [SerializeField] private Door[] doors; // Indexed by Direction
    [SerializeField] private GameObject skullEyes;
    [SerializeField] private SpriteRenderer[] flames;
    [SerializeField] private Sprite[] flameFrames;
    [SerializeField] private SpriteRenderer eyelid;
    [SerializeField] private Spectator[] spectators;
    [SerializeField] private Vector2 blinkInterval = new(0.15f, 0.65f);
    [SerializeField] private float blinkDuration = 0.12f;

    [System.Serializable]
    private struct Spectator
    {
        public Vector2 position;
        public Sprite closedEyes;
    }

    private readonly System.Random _random = new();
    private float _crowdTimer;
    private float _skullTimer;
    private float _fireTimer;
    private int _frame;
    private int _spectator;

    public void Initialize(FloorNode room)
    {
        enabled = false;
        for (int i = 0; i < doors.Length; i++)
        {
            int? id = room.neighbors[i];
            doors[i].gameObject.SetActive(id.HasValue);
            if (id.HasValue)
                doors[i].Initialize((Direction)i, id.Value);
        }
        _skullTimer = _random.Next(25, 55) * 0.1f;
        _crowdTimer = NextBlink();
        _spectator = _random.Next(spectators.Length);
    }

    public void SetDoorsLocked(bool locked)
    {
        foreach (var door in doors)
            if (door.gameObject.activeSelf)
                door.SetLocked(locked);
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        _fireTimer -= dt;
        _crowdTimer -= dt;
        _skullTimer -= dt;
        if (_fireTimer <= 0f) AnimateFire();
        if (_crowdTimer <= 0f) Blink();
        if (skullEyes && _skullTimer <= 0f && doors[(int)Direction.North].gameObject.activeSelf)
        {
            skullEyes.SetActive(!skullEyes.activeSelf);
            _skullTimer = skullEyes.activeSelf ? _random.Next(30, 75) * 0.1f : 0.16f;
        }
    }

    private void AnimateFire()
    {
        _fireTimer = 0.115f;
        _frame = (_frame + 1) % 4;
        for (int i = 0; i < flames.Length; i++)
        {
            var flame = flames[i];
            int phase = (_frame + i) % 4;
            flame.sprite = flameFrames[phase % 2];
            flame.flipX = phase >= 2;
        }
    }

    private float NextBlink() =>
        Mathf.Lerp(blinkInterval.x, blinkInterval.y, (float)_random.NextDouble());

    private void Blink()
    {
        eyelid.enabled = !eyelid.enabled;
        if (eyelid.enabled)
        {
            var spectator = spectators[_spectator];
            _spectator = (_spectator + 1) % spectators.Length;
            eyelid.transform.localPosition = spectator.position;
            eyelid.sprite = spectator.closedEyes;
        }
        _crowdTimer = eyelid.enabled ? blinkDuration : NextBlink();
    }
}
