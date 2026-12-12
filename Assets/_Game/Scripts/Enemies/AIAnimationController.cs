using Pathfinding;
using UnityEngine;

[RequireComponent(typeof(AIPath), typeof(SpriteRenderer))]
public sealed class AIAnimationController : MonoBehaviour
{
    private static readonly int Speed = Animator.StringToHash("Speed");
    private Animator _animator;
    private AIPath _path;
    private SpriteRenderer _sprite;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _path = GetComponent<AIPath>();
        _sprite = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        var velocity = _path.velocity;
        if (_animator != null) _animator.SetFloat(Speed, velocity.magnitude);
        if (Mathf.Abs(velocity.x) > 0.001f) _sprite.flipX = velocity.x < 0f;
    }
}
