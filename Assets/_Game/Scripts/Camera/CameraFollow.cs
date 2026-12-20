using ChaosArena.Shared;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private float panSpeed = 6f;
    [SerializeField] private float verticalOffset;
    [SerializeField] private ArenaStands sideStands;
    [SerializeField] private float bossSize = 9.65f;

    private Camera _camera;
    private GameObject _bossBackdrop;
    private float _normalSize;
    private float _targetSize;
    private Vector2Int _screen;
    private bool _transitioning;
    private Vector3 _target;

    private float _shakeTimeRemaining;
    private float _shakeMagnitude;
    private Vector3 _appliedShakeOffset;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
        _normalSize = _camera.orthographicSize;
    }

    public void Shake(float duration, float magnitude)
    {
        _shakeTimeRemaining = duration;
        _shakeMagnitude = magnitude;
    }

    public void PanToRoom(Room room)
    {
        if (room.BossBackdrop) _bossBackdrop = room.BossBackdrop;
        _targetSize = room.BossBackdrop ? bossSize : _normalSize;
        _target = CameraPosition(room.Center);
        _transitioning = true;
    }

    public void SnapToRoom(Room room)
    {
        _bossBackdrop = room.BossBackdrop;
        SetZoom(_bossBackdrop ? bossSize : _normalSize);
        transform.position = CameraPosition(room.Center);
        _appliedShakeOffset = Vector3.zero;
        _transitioning = false;
    }

    private Vector3 CameraPosition(Vector3 center) =>
        new(center.x, center.y + verticalOffset, transform.position.z);

    private void SetZoom(float size)
    {
        _camera.orthographicSize = size;
        // The oversized stands overlap adjacent rooms. Swap them halfway through the pan.
        bool showArena = size > (_normalSize + bossSize) * 0.5f;
        if (_bossBackdrop && _bossBackdrop.activeSelf != showArena)
            _bossBackdrop.SetActive(showArena);
        if (sideStands) sideStands.enabled = !showArena;
    }

    private void FitArena(int width, int height)
    {
        _screen = new Vector2Int(width, height);
        if (width <= 0 || height <= 0) return;
        _camera.rect = HudLayout.Viewport((float)width / height);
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
            float t = panSpeed * Time.deltaTime;
            transform.position = Vector3.Lerp(transform.position, _target, t);
            SetZoom(Mathf.Lerp(_camera.orthographicSize, _targetSize, t));
            if (Vector3.Distance(transform.position, _target) < 0.05f)
            {
                transform.position = _target;
                SetZoom(_targetSize);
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
