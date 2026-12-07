using Game.Combat;
using UnityEngine;

namespace Game.Weapon
{
    /// <summary>
    /// Контракт управления оружием и получения его боевых параметров в контроллере.
    /// </summary>
    public interface IWeaponControl
    {
        /// <summary>
        /// Экипировано ли в данный момент какое-либо оружие.
        /// </summary>
        bool HasWeapon { get; }

        /// <summary>
        /// Текущая конфигурация экипированного оружия (или <see langword="null"/>, если оружие снято).
        /// </summary>
        WeaponConfig CurrentConfig { get; }

        /// <summary>
        /// Тип текущего экипированного оружия (ближний или дальний бой).
        /// </summary>
        WeaponType WeaponType { get; }

        /// <summary>
        /// Выполняется ли в данный момент активная атака.
        /// </summary>
        bool IsAttacking { get; }

        /// <summary>
        /// Данные текущей активной атаки (или <see langword="null"/>, если атака не выполняется).
        /// </summary>
        AttackData CurrentAttack { get; }

        /// <summary>
        /// Текущий индекс удара в активной серии комбо.
        /// </summary>
        int ComboIndex { get; }

        /// <summary>
        /// Категория текущей активной серии комбо (или <see langword="null"/>, если серия не начата).
        /// </summary>
        AttackCategory? ActiveComboCategory { get; }

        /// <summary>
        /// Данные атаки в прыжке текущего оружия.
        /// </summary>
        AttackData JumpAttack { get; }

        /// <summary>
        /// Данные атаки после уклонения текущего оружия.
        /// </summary>
        AttackData DodgeAttack { get; }

        /// <summary>
        /// Обновляет внутренние таймеры оружия (сброс окна комбо) за прошедший кадр.
        /// </summary>
        /// <param name="deltaTime">Время, прошедшее с предыдущего кадра (сек).</param>
        void Tick(float deltaTime);

        /// <summary>
        /// Экипирует указанную конфигурацию оружия со сбросом текущего состояния комбо.
        /// </summary>
        /// <param name="config">Конфигурация оружия (или <see langword="null"/> для снятия оружия).</param>
        void Equip(WeaponConfig config);

        /// <summary>
        /// Возвращает следующую комбо-атаку выбранной категории без запуска удара.
        /// </summary>
        /// <param name="category">Категория атаки (лёгкая или тяжёлая).</param>
        /// <returns>Данные следующей атаки или <see langword="null"/>, если серия пуста.</returns>
        AttackData PeekComboAttack(AttackCategory category);

        /// <summary>
        /// Запускает следующую комбо-атаку выбранной категории.
        /// </summary>
        /// <param name="category">Категория атаки (лёгкая или тяжёлая).</param>
        /// <param name="attackerStrength">Актуальная сила атакующего на момент начала удара.</param>
        /// <returns>Данные выбранной атаки из серии комбо или <see langword="null"/>, если атака недоступна.</returns>
        AttackData StartComboAttack(AttackCategory category, int attackerStrength);

        /// <summary>
        /// Запускает атаку в прыжке со сбросом текущей серии комбо.
        /// </summary>
        /// <param name="attackerStrength">Актуальная сила атакующего на момент начала удара.</param>
        /// <returns>Данные атаки в прыжке или <see langword="null"/>, если атака не задана.</returns>
        AttackData StartJumpAttack(int attackerStrength);

        /// <summary>
        /// Запускает атаку после уклонения (переката) со сбросом текущей серии комбо.
        /// </summary>
        /// <param name="attackerStrength">Актуальная сила атакующего на момент начала удара.</param>
        /// <returns>Данные атаки после уклонения или <see langword="null"/>, если атака не задана.</returns>
        AttackData StartDodgeAttack(int attackerStrength);

        /// <summary>
        /// Запускает контратаку после парирования со сбросом текущей серии комбо.
        /// </summary>
        /// <param name="attackerStrength">Актуальная сила атакующего на момент начала удара.</param>
        /// <returns>Данные контратаки или <see langword="null"/>, если атака не задана.</returns>
        AttackData StartParryAttack(int attackerStrength);

        /// <summary>
        /// Формирует структуру попадания для текущей активной атаки с заданным направлением удара.
        /// </summary>
        /// <param name="hitDirection">Нормализованный вектор направления удара.</param>
        /// <returns>Готовая структура <see cref="HitData"/> с рассчитанным уроном и эффектами.</returns>
        HitData CreateHitData(Vector3 hitDirection);

        /// <summary>
        /// Завершает текущую фазу удара (таймер окна комбо продолжает отсчитываться).
        /// </summary>
        void EndAttack();
    }
}
