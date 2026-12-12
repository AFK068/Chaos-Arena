using System.Collections;
using Pathfinding;
using UnityEngine;

[RequireComponent(typeof(AIPath), typeof(Rigidbody2D), typeof(SpriteSheetAnimator))]
public sealed class BossMotor : MonoBehaviour
{
    [SerializeField] private bool spriteLooksRightAtPositiveScaleX = true;

    private AIPath _path;
    private EnemyStatusEffects _effects;
    private Rigidbody2D _body;
    public SpriteSheetAnimator Animation { get; private set; }

    private void Awake()
    {
        _path = GetComponent<AIPath>();
        _effects = GetComponent<EnemyStatusEffects>();
        _body = GetComponent<Rigidbody2D>();
        Animation = GetComponent<SpriteSheetAnimator>();
    }

    public void MoveTo(Vector3 target, float speed)
    {
        Face(target.x - transform.position.x);
        _path.canMove = true;
        _path.maxSpeed = speed * _effects.SpeedMultiplier;
        _path.destination = target;
    }

    public void Stop()
    {
        _path.canMove = false;
        _path.destination = transform.position;
        _body.linearVelocity = Vector2.zero;
    }

    public void Face(float direction)
    {
        if (Mathf.Abs(direction) < 0.01f) return;
        bool positive = (direction > 0) == spriteLooksRightAtPositiveScaleX;
        var scale = transform.localScale;
        if ((scale.x > 0) == positive) return;
        scale.x = -scale.x;
        transform.localScale = scale;
    }

    public IEnumerator Dash(Vector2 direction, float speed, float duration, float maxDistance)
    {
        Stop();
        Face(direction.x);
        Vector2 start = _body.position;
        Vector2 velocity = direction.normalized * speed;
        var step = new WaitForFixedUpdate();
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.fixedDeltaTime)
        {
            if ((_body.position - start).sqrMagnitude >= maxDistance * maxDistance) break;
            _body.linearVelocity = velocity;
            yield return step;
        }
        _body.linearVelocity = Vector2.zero;
    }
}
