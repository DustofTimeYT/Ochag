using System.Collections.Generic;
using Game.Combat;
using Game.Utils;
using UnityEngine;

namespace Game.Weapon
{
    /// <summary>
    /// Триггерный хитбокс оружия ближнего боя. Регистрирует попадания за один взмах.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class WeaponHitbox : MonoBehaviour
    {
        [SerializeField] private Collider _hitboxCollider;

        private readonly HashSet<IDamageable> _hitTargets = new();

        private IWeaponControl _weaponControl;
        private Transform _attackerTransform;
        private Collider _attackerCollider;

        private void Awake()
        {
            if (!this.CheckComponent(ref _hitboxCollider))
                return;

            _hitboxCollider.isTrigger = true;
            _hitboxCollider.enabled = false;
        }

        /// <summary>
        /// Инициализирует хитбокс контрактом оружия и ссылками на атакующего для защиты от самоурона.
        /// </summary>
        /// <param name="weaponControl">Контракт управления оружием для сборки данных попадания.</param>
        /// <param name="attackerTransform">Трансформ атакующего для расчёта направления удара.</param>
        /// <param name="attackerCollider">Основной коллайдер атакующего для исключения самоурона.</param>
        public void Init(IWeaponControl weaponControl, Transform attackerTransform, Collider attackerCollider)
        {
            _weaponControl = weaponControl;
            _attackerTransform = attackerTransform;
            _attackerCollider = attackerCollider;
        }

        /// <summary>
        /// Включает триггерный коллайдер хитбокса на активную фазу удара.
        /// </summary>
        public void Activate()
        {
            _hitTargets.Clear();
            _hitboxCollider.enabled = true;
        }

        /// <summary>
        /// Выключает триггерный коллайдер хитбокса по завершении активной фазы удара или при его прерывании.
        /// </summary>
        public void Deactivate()
        {
            _hitboxCollider.enabled = false;
            _hitTargets.Clear();
        }

        private void OnTriggerEnter(Collider hitCollider)
        {
            if (_weaponControl == null || hitCollider == _attackerCollider)
                return;

            if (!hitCollider.TryGetComponent<IDamageable>(out var damageableTarget))
                return;

            if (!_hitTargets.Add(damageableTarget))
                return;

            Vector3 hitDirection = _attackerTransform != null
                ? hitCollider.transform.position - _attackerTransform.position
                : transform.forward;
            hitDirection.y = 0f;

            if (hitDirection.sqrMagnitude > 0.0001f)
                hitDirection.Normalize();

            HitData hitData = _weaponControl.CreateHitData(hitDirection);
            damageableTarget.TakeHit(in hitData);
        }
    }
}
