using UnityEngine;

namespace Game.Weapon
{
    /// <summary>
    /// Визуальное и физическое представление префаба оружия в руке персонажа.
    /// </summary>
    public class WeaponView : MonoBehaviour
    {
        [Tooltip("Хитбокс лезвия (для оружия ближнего боя).")]
        [SerializeField] private WeaponHitbox _hitbox;

        /// <summary>
        /// Триггерный хитбокс лезвия (используется оружием ближнего боя).
        /// </summary>
        public WeaponHitbox Hitbox => _hitbox;

        [Tooltip("Точка вылета снаряда (для лука или оружия дальнего боя).")]
        [SerializeField] private Transform _firePoint;

        /// <summary>
        /// Точка спавна снаряда (используется оружием дальнего боя).
        /// </summary>
        public Transform FirePoint => _firePoint;
    }
}
