/// <summary>
/// Изменяемое состояние текущего экипированного оружия в игровой сессии.
/// </summary>
public class WeaponSessionData
{
    public bool IsAttacking { get; set; }
    public AttackData CurrentAttack { get; set; }
    public int CachedAttackerStrength { get; set; }

    public AttackCategory? ActiveComboCategory { get; set; }
    public int ComboIndex { get; set; }
    public float ComboResetTimer { get; set; }
}
