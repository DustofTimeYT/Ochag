using UnityEngine;

/// <summary>
/// Поведение состояния атаки в Animator: уведомляет контроллер оружия о выходе из состояния.
/// </summary>
public class AttackStateBehaviour : StateMachineBehaviour
{
    private EntityWeaponController _weaponController;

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
