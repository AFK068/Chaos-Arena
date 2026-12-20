using UnityEngine;

// The boss room is a dead end. Its single way back lights up after the fight.
[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public sealed class ArenaReturn : MonoBehaviour
{
    private Direction _direction;
    private int _targetId = -1;

    public void Initialize(FloorNode room)
    {
        int side = System.Array.FindIndex(room.neighbors, id => id.HasValue);
        if (side < 0) return;

        _direction = (Direction)side;
        _targetId = room.neighbors[side].Value;
        var offset = _direction switch
        {
            Direction.North => Vector2.up * 5.25f,
            Direction.South => Vector2.down * 5.25f,
            Direction.East => Vector2.right * 9.2f,
            _ => Vector2.left * 9.2f
        };
        transform.localPosition = offset;
        transform.up = offset.normalized;
    }

    public void Open() => GetComponent<SpriteRenderer>().enabled = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_targetId >= 0 && other.CompareTag("Player") && GetComponent<SpriteRenderer>().enabled)
            FloorManager.Instance.TransitionToRoom(_targetId, _direction);
    }
}
