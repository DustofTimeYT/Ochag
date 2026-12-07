using UnityEngine;

namespace Game.Weapon
{
    /// <summary>
    /// Поведение состояния атаки в Animator: уведомляет контроллер оружия о выходе из состояния.
    /// </summary>
    public class AttackStateBehaviour : StateMachineBehaviour
    {
        private EntityWeaponController _weaponController;

        /// <summary>
        /// Вызывается при выходе из состояния атаки в графе аниматора.
        /// </summary>
        /// <param name="animator">Экземпляр аниматора.</param>
        /// <param name="stateInfo">Информация о завершённом состоянии.</param>
        /// <param name="layerIndex">Индекс слоя аниматора.</param>
        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (_weaponController == null)
            {
                _weaponController = animator.GetComponentInParent<EntityWeaponController>();
            }

            if (_weaponController != null)
            {
                _weaponController.NotifyAttackStateExited(stateInfo.shortNameHash);
            }
        }
    }
}
