using UnityEngine;

namespace ChaosArena.Shared
{
    // Отсчёт идёт по игровому времени. Обновление эффекта не сдвигает очередной тик.
    public struct DamageOverTime
    {
        private float _end;
        private float _nextTick;
        private float _interval;
        private float _power;
        private float _remainder;

        public bool Active(float now) => now < _end;

        public void Apply(float now, float duration, float power, float interval)
        {
            if (duration <= 0f) return;
            _interval = Mathf.Max(0.05f, interval);
            if (!Active(now))
            {
                _nextTick = now + _interval;
                _remainder = 0f;
            }
            _end = now + duration;
            _power = Mathf.Max(0f, power);
        }

        public int Tick(float now)
        {
            if (_interval <= 0f || _nextTick > now || _nextTick > _end) return 0;

            float until = Mathf.Min(now, _end);
            int ticks = 1 + Mathf.FloorToInt((until - _nextTick) / _interval);
            _nextTick += ticks * _interval;
            _remainder += ticks * _power;
            int damage = Mathf.FloorToInt(_remainder);
            _remainder -= damage;
            return damage;
        }
    }
}
