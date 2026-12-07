using Game.Combat;
using Game.Utils;
using UnityEngine;

namespace Game.Weapon
{
    /// <summary>
    /// Физический или магический снаряд (стрела, огненный шар), выпускаемый при дальней атаке.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class Projectile : MonoBehaviour
    {
        [Tooltip("Скорость полёта снаряда (м/с).")]
        [Min(0.1f)][SerializeField] private float _speed = 20f;

        [Tooltip("Максимальное время жизни снаряда до автоуничтожения (сек).")]
        [Min(0.1f)][SerializeField] private float _lifeTime = 5f;

        [SerializeField] private Collider _projectileCollider;

        private HitData _hitData;
        private Collider _attackerCollider;
        private float _remainingLifeTime;
        private bool _isLaunched;

        private void Awake()
        {
            if (!this.CheckComponent(ref _projectileCollider))
                return;

            _projectileCollider.isTrigger = true;
        }

        /// <summary>
        /// Запускает снаряд в заданном направлении с готовыми данными попадания.
        /// </summary>
        /// <param name="hitData">Сформированные данные урона и эффектов текущего выстрела.</param>
        /// <param name="direction">Направление полёта снаряда.</param>
        /// <param name="attackerCollider">Основной коллайдер стрелка для исключения самоурона.</param>
        public void Launch(in HitData hitData, Vector3 direction, Collider attackerCollider)
        {
            _hitData = hitData;
            _attackerCollider = attackerCollider;
            _remainingLifeTime = _lifeTime;

            direction.y = 0f;
            if (direction.sqrMagnitude > 0.0001f)
                transform.forward = direction.normalized;

            _isLaunched = true;
        }

        private void Update()
        {
            if (!_isLaunched)
                return;

            transform.position += transform.forward * (_speed * Time.deltaTime);

            _remainingLifeTime -= Time.deltaTime;
            if (_remainingLifeTime <= 0f)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter(Collider hitCollider)
        {
            if (!_isLaunched || hitCollider == _attackerCollider)
                return;

            if (hitCollider.TryGetComponent<IDamageable>(out var damageableTarget))
            {
                damageableTarget.TakeHit(in _hitData);
            }

            Destroy(gameObject);
        }
    }
}
