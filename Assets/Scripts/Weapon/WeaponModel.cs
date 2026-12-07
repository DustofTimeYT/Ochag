using System;
using Game.Combat;
using Game.Utils;
using UnityEngine;

namespace Game.Weapon
{
    /// <summary>
    /// Модель оружия: хранит текущий конфиг, состояние сессии и делегирует правила в <see cref="WeaponGameLogic"/>.
    /// </summary>
    public class WeaponModel : IWeaponReadonly, IWeaponControl, ITickable
    {
        /// <summary>
        /// Событие, вызываемое при смене или снятии оружия.
        /// </summary>
        public event Action OnWeaponChanged;

        private readonly WeaponSessionData _sessionData;
        private readonly WeaponGameLogic _gameLogic;
        private WeaponConfig _config;

        /// <summary>
        /// Экипировано ли в данный момент какое-либо оружие.
        /// </summary>
        public bool HasWeapon => _config != null;

        /// <summary>
        /// Ключ локализации названия текущего оружия.
        /// </summary>
        public string LocalizationKey => _config != null ? _config.LocalizationKey : string.Empty;

        /// <summary>
        /// Текущая конфигурация экипированного оружия.
        /// </summary>
        public WeaponConfig CurrentConfig => _config;

        /// <summary>
        /// Тип текущего экипированного оружия (ближний или дальний бой).
        /// </summary>
        public WeaponType WeaponType => _config != null ? _config.WeaponType : WeaponType.Melee;

        /// <summary>
        /// Выполняется ли в данный момент активная атака.
        /// </summary>
        public bool IsAttacking => _sessionData.IsAttacking;

        /// <summary>
        /// Данные текущей активной атаки (или <see langword="null"/>, если атака не выполняется).
        /// </summary>
        public AttackData CurrentAttack => _sessionData.CurrentAttack;

        /// <summary>
        /// Текущий индекс удара в активной серии комбо.
        /// </summary>
        public int ComboIndex => _sessionData.ComboIndex;

        /// <summary>
        /// Категория текущей активной серии комбо (или <see langword="null"/>, если серия не начата).
        /// </summary>
        public AttackCategory? ActiveComboCategory => _sessionData.ActiveComboCategory;

        /// <summary>
        /// Данные атаки в прыжке текущего оружия.
        /// </summary>
        public AttackData JumpAttack => _config != null ? _config.JumpAttack : null;

        /// <summary>
        /// Данные атаки после уклонения текущего оружия.
        /// </summary>
        public AttackData DodgeAttack => _config != null ? _config.DodgeAttack : null;

        /// <summary>
        /// Инициализирует модель оружия с данными сессии, правилами логики и опциональным стартовым конфигом.
        /// </summary>
        /// <param name="sessionData">Экземпляр данных сессии оружия.</param>
        /// <param name="gameLogic">Экземпляр правил логики оружия.</param>
        /// <param name="initialConfig">Начальная конфигурация оружия (необязательно).</param>
        public WeaponModel(WeaponSessionData sessionData, WeaponGameLogic gameLogic, WeaponConfig initialConfig = null)
        {
            _sessionData = sessionData ?? throw new ArgumentNullException(nameof(sessionData));
            _gameLogic = gameLogic ?? throw new ArgumentNullException(nameof(gameLogic));
            _config = initialConfig;
        }

        /// <summary>
        /// Обновляет таймер сброса комбо за прошедший кадр.
        /// </summary>
        /// <param name="deltaTime">Время, прошедшее с предыдущего кадра (сек).</param>
        public void Tick(float deltaTime)
        {
            _gameLogic.UpdateComboTimer(_sessionData, deltaTime);
        }

        /// <summary>
        /// Экипирует указанную конфигурацию оружия со сбросом текущего состояния комбо.
        /// </summary>
        /// <param name="config">Конфигурация оружия (или <see langword="null"/> для снятия оружия).</param>
        public void Equip(WeaponConfig config)
        {
            _gameLogic.ResetState(_sessionData);
            _config = config;
            OnWeaponChanged?.Invoke();
        }

        /// <summary>
        /// Возвращает следующую комбо-атаку выбранной категории без запуска удара.
        /// </summary>
        /// <param name="category">Категория атаки (лёгкая или тяжёлая).</param>
        /// <returns>Данные следующей атаки или <see langword="null"/>, если серия пуста.</returns>
        public AttackData PeekComboAttack(AttackCategory category)
        {
            return _gameLogic.PeekComboAttack(_sessionData, _config, category);
        }

        /// <summary>
        /// Запускает следующую комбо-атаку выбранной категории.
        /// </summary>
        /// <param name="category">Категория атаки (лёгкая или тяжёлая).</param>
        /// <param name="attackerStrength">Актуальная сила атакующего на момент начала удара.</param>
        /// <returns>Данные выбранной атаки из серии комбо или <see langword="null"/>, если атака недоступна.</returns>
        public AttackData StartComboAttack(AttackCategory category, int attackerStrength)
        {
            return _gameLogic.StartComboAttack(_sessionData, _config, category, attackerStrength);
        }

        /// <summary>
        /// Запускает атаку в прыжке со сбросом текущей серии комбо.
        /// </summary>
        /// <param name="attackerStrength">Актуальная сила атакующего на момент начала удара.</param>
        /// <returns>Данные атаки в прыжке или <see langword="null"/>, если атака не задана.</returns>
        public AttackData StartJumpAttack(int attackerStrength)
        {
            return _config != null
                ? _gameLogic.StartContextAttack(_sessionData, _config, _config.JumpAttack, attackerStrength)
                : null;
        }

        /// <summary>
        /// Запускает атаку после уклонения со сбросом текущей серии комбо.
        /// </summary>
        /// <param name="attackerStrength">Актуальная сила атакующего на момент начала удара.</param>
        /// <returns>Данные атаки после уклонения или <see langword="null"/>, если атака не задана.</returns>
        public AttackData StartDodgeAttack(int attackerStrength)
        {
            return _config != null
                ? _gameLogic.StartContextAttack(_sessionData, _config, _config.DodgeAttack, attackerStrength)
                : null;
        }

        /// <summary>
        /// Запускает контратаку после парирования со сбросом текущей серии комбо.
        /// </summary>
        /// <param name="attackerStrength">Актуальная сила атакующего на момент начала удара.</param>
        /// <returns>Данные контратаки или <see langword="null"/>, если атака не задана.</returns>
        public AttackData StartParryAttack(int attackerStrength)
        {
            return _config != null
                ? _gameLogic.StartContextAttack(_sessionData, _config, _config.ParryAttack, attackerStrength)
                : null;
        }

        /// <summary>
        /// Формирует структуру попадания для текущей активной атаки с заданным направлением удара.
        /// </summary>
        /// <param name="hitDirection">Нормализованный вектор направления удара.</param>
        /// <returns>Готовая структура <see cref="HitData"/> с рассчитанным уроном и эффектами.</returns>
        public HitData CreateHitData(Vector3 hitDirection)
        {
            return _gameLogic.CreateHitData(_sessionData, _config, hitDirection);
        }

        /// <summary>
        /// Завершает текущую фазу удара (таймер окна комбо продолжает отсчитываться).
        /// </summary>
        public void EndAttack()
        {
            _gameLogic.EndAttack(_sessionData);
        }
    }
}
