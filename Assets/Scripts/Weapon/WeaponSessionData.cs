namespace Game.Weapon
{
    /// <summary>
    /// Изменяемое состояние текущего экипированного оружия в игровой сессии.
    /// </summary>
    public class WeaponSessionData
    {
        /// <summary>
        /// Выполняется ли активная фаза атаки в данный момент.
        /// </summary>
        public bool IsAttacking { get; set; }

        /// <summary>
        /// Данные текущей выполняемой атаки (или <see langword="null"/>, если атака не выполняется).
        /// </summary>
        public AttackData CurrentAttack { get; set; }

        /// <summary>
        /// Зафиксированная сила атакующего на момент начала удара.
        /// </summary>
        public int CachedAttackerStrength { get; set; }

        /// <summary>
        /// Категория текущей активной комбо-серии (или <see langword="null"/>, если серия не начата).
        /// </summary>
        public AttackCategory? ActiveComboCategory { get; set; }

        /// <summary>
        /// Индекс последнего выполненного удара в активной серии комбо.
        /// </summary>
        public int ComboIndex { get; set; }

        /// <summary>
        /// Оставшееся время до сброса текущей серии комбо (сек).
        /// </summary>
        public float ComboResetTimer { get; set; }
    }
}
