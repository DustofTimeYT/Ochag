using System;
using Game.Utils;

namespace Game.Entity
{
    /// <summary>
    /// Абстрактный фасад для связи логики и данных сессии существ с контроллерами и UI.
    /// </summary>
    /// <typeparam name="TSessionData">Тип данных сессии (наследник <see cref="EntitySessionData"/>).</typeparam>
    /// <typeparam name="TGameLogic">Тип игровой логики (наследник <see cref="EntityGameLogic"/>).</typeparam>
    public abstract class EntityModel<TSessionData, TGameLogic> :
        IMoveControl, IBattleModeControl, IDodgeControl, IHealthControl, IStaminaControl,
        IHealthReadonly, IStatsReadonly, IBattleModeReadonly,
        ITickable
        where TSessionData : EntitySessionData
        where TGameLogic : EntityGameLogic
    {
        /// <summary>
        /// Данные игровой сессии сущности.
        /// </summary>
        protected readonly TSessionData SessionData;

        /// <summary>
        /// Экземпляр правил игровой логики сущности.
        /// </summary>
        protected readonly TGameLogic GameLogic;

        /// <summary>
        /// Инициализирует модель сущности и рассчитывает стартовые показатели здоровья и выносливости.
        /// </summary>
        /// <param name="sessionData">Данные игровой сессии сущности.</param>
        /// <param name="gameLogic">Экземпляр правил игровой логики.</param>
        protected EntityModel(TSessionData sessionData, TGameLogic gameLogic)
        {
            SessionData = sessionData ?? throw new ArgumentNullException(nameof(sessionData));
            GameLogic = gameLogic ?? throw new ArgumentNullException(nameof(gameLogic));

            GameLogic.RecalculateMaxHP(SessionData);
            SessionData.MaxStamina = SessionData.BaseMaxStamina;
            SessionData.CurrentHP = SessionData.MaxHP;
            SessionData.CurrentStamina = SessionData.MaxStamina;
        }

        /// <inheritdoc />
        public int Strength => SessionData.Strength;

        /// <inheritdoc />
        public int Agility => SessionData.Agility;

        /// <inheritdoc />
        public int Vitality => SessionData.Vitality;

        /// <inheritdoc />
        public int MaxHP => SessionData.MaxHP;

        /// <inheritdoc />
        public int CurrentHP => SessionData.CurrentHP;

        /// <inheritdoc />
        public float MaxWalkingSpeed => SessionData.MaxWalkingSpeed;

        /// <inheritdoc />
        public float MaxRunningSpeed => SessionData.MaxRunningSpeed;

        /// <inheritdoc />
        public float MaxSprintingSpeed => SessionData.MaxSprintingSpeed;

        /// <inheritdoc />
        public float MaxJumpHeight => SessionData.MaxJumpHeight;

        /// <inheritdoc />
        public float DodgeDistance => SessionData.DodgeDistance;

        /// <inheritdoc />
        public float DodgeDuration => SessionData.DodgeDuration;

        /// <inheritdoc />
        public float DodgeCooldown => SessionData.DodgeCooldown;

        /// <inheritdoc />
        public bool IsBattleMode => SessionData.IsBattleMode;

        /// <inheritdoc />
        public void ApplyDamage(int damage) => GameLogic.ApplyDamage(SessionData, damage);

        /// <inheritdoc />
        public bool TryStartDodge() => GameLogic.TryStartDodge(SessionData);

        /// <inheritdoc />
        public void SetDodging(bool isDodging) => GameLogic.SetDodging(SessionData, isDodging);

        /// <inheritdoc />
        public void SetBattleMode(bool isBattleMode) => SessionData.IsBattleMode = isBattleMode;

        /// <inheritdoc />
        public void Tick(float deltaTime) => GameLogic.UpdateStaminaRegen(SessionData, deltaTime);

        /// <inheritdoc />
        public bool TrySprint(float deltaTime) => GameLogic.TryConsumeSprintStamina(SessionData, deltaTime);

        /// <inheritdoc />
        public bool TryConsumeActionStamina(float staminaCost) => GameLogic.TryConsumeActionStamina(SessionData, staminaCost);
    }
}
