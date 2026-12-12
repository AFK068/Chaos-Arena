using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private float panSpeed = 6f;
    [SerializeField] private float verticalOffset;

    private Vector2Int _screen;
    private bool _transitioning;
    private Vector3 _target;

    private float _shakeTimeRemaining;
    private float _shakeMagnitude;
    private Vector3 _appliedShakeOffset;

    public void Shake(float duration, float magnitude)
    {
        _shakeTimeRemaining = duration;
        _shakeMagnitude = magnitude;
    }

    public void PanToRoom(Vector3 roomCenter)
    {
        _target = CameraPosition(roomCenter);
        _transitioning = true;
    }

    public void SnapToRoom(Vector3 roomCenter)
    {
        transform.position = CameraPosition(roomCenter);
        _appliedShakeOffset = Vector3.zero;
        _transitioning = false;
    }

    private Vector3 CameraPosition(Vector3 center) =>
        new(center.x, center.y + verticalOffset, transform.position.z);

    private void FitArena(int width, int height)
    {
        _screen = new Vector2Int(width, height);
        if (width <= 0 || height <= 0) return;
        float aspect = (float)width / height;
        float w = Mathf.Min(1f, 1.82f / aspect);
        float h = Mathf.Min(1f, aspect / 1.44f);
        GetComponent<Camera>().rect = new Rect((1f - w) / 2f, (1f - h) / 2f, w, h);
    }

    private void LateUpdate()
    {
        if (_screen.x != Screen.width || _screen.y != Screen.height)
            FitArena(Screen.width, Screen.height);

        // Снимаем shake-смещение прошлого кадра, чтобы Lerp работал по чистой базовой позиции
        transform.position -= _appliedShakeOffset;
        _appliedShakeOffset = Vector3.zero;

        if (_transitioning)
        {
            transform.position = Vector3.Lerp(transform.position, _target, panSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, _target) < 0.05f)
            {
                transform.position = _target;
                _transitioning = false;
            }
        }

        if (_shakeTimeRemaining > 0f)
        {
            _shakeTimeRemaining -= Time.deltaTime;
            Vector2 offset = Random.insideUnitCircle * _shakeMagnitude;
            _appliedShakeOffset = new Vector3(offset.x, offset.y, 0f);
            transform.position += _appliedShakeOffset;
        }
    }
}
