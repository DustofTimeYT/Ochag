/// <summary>
/// Контракт управления оружием и получения его боевых параметров в контроллере.
/// </summary>
public interface IWeaponControl
{
    bool HasWeapon { get; }
    WeaponType WeaponType { get; }
    bool IsAttacking { get; }
    AttackData CurrentAttack { get; }

    void Equip(WeaponConfig config);

    AttackData StartComboAttack(AttackCategory category, int attackerStrength);
    AttackData StartJumpAttack(int attackerStrength);
    AttackData StartDodgeAttack(int attackerStrength);
    AttackData StartParryAttack(int attackerStrength);

    int CalculateCurrentAttackDamage();
    void EndAttack();
}
