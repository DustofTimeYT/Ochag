using AnimationEventNotifies;
using Game.Combat;
using Game.Entity;
using Game.Utils;
using Reflex.Attributes;
using UnityEngine;

namespace Game.Weapon
{
    /// <summary>
    /// Контроллер оружия на сущности: управляет префабом оружия в руке,
    /// перегрузкой анимаций атак (Attack_A / Attack_B), проверкой выносливости и Animation Events.
    /// </summary>
    public class EntityWeaponController : MonoBehaviour
    {
        private const float DefaultComboWindowNormalizedTime = 0.66f;

        [Header("Ссылки на компоненты и точки крепления")]
        [SerializeField] private Animator _animator;
        [SerializeField] private Collider _attackerCollider;

        [Tooltip("Точка крепления префаба оружия (в правой руке скелета).")]
        [SerializeField] private Transform _weaponSocket;

        [Tooltip("Точка вылета снаряда по умолчанию (если у оружия нет отдельного WeaponView с FirePoint).")]
        [SerializeField] private Transform _defaultFirePoint;

        [Header("Клипы-заглушки для перегрузки анимаций")]
        [Tooltip("Исходный клип-заглушка из состояния Attack_A базового AnimatorController.")]
        [SerializeField] private AnimationClip _attackSlotAClip;

        [Tooltip("Исходный клип-заглушка из состояния Attack_B базового AnimatorController.")]
        [SerializeField] private AnimationClip _attackSlotBClip;

        private IWeaponControl _weaponControl;
        private IStatsReadonly _stats;
        private IStaminaControl _staminaControl;

        private AnimatorOverrideController _overrideController;
        private WeaponView _currentWeaponView;
        private bool _useSlotA = true;
        private int _activeSlotHash;

        /// <summary>
        /// Выполняется ли в данный момент атака.
        /// </summary>
        public bool IsAttacking => _weaponControl != null && _weaponControl.IsAttacking;

        /// <summary>
        /// Внедряет зависимости оружия, характеристик и расхода выносливости через DI.
        /// </summary>
        /// <param name="weaponControl">Контракт управления оружием.</param>
        /// <param name="stats">Контракт чтения характеристик сущности.</param>
        /// <param name="staminaControl">Контракт расхода выносливости на боевые действия.</param>
        [Inject]
        public void Init(IWeaponControl weaponControl, IStatsReadonly stats, IStaminaControl staminaControl)
        {
            _weaponControl = weaponControl;
            _stats = stats;
            _staminaControl = staminaControl;
        }

        private void Awake()
        {
            if (!CheckValidRef())
            {
                enabled = false;
                return;
            }

            if (_animator.runtimeAnimatorController != null)
            {
                _overrideController = new AnimatorOverrideController(_animator.runtimeAnimatorController);
                _animator.runtimeAnimatorController = _overrideController;
            }
        }

        private void Start()
        {
            if (_weaponControl != null && _weaponControl.CurrentConfig != null)
            {
                SpawnWeaponView(_weaponControl.CurrentConfig);
            }
        }

        /// <summary>
        /// Обновляет таймеры оружия (окно сброса комбо) за прошедший кадр.
        /// </summary>
        /// <param name="deltaTime">Время, прошедшее с предыдущего кадра (сек).</param>
        public void Tick(float deltaTime)
        {
            _weaponControl?.Tick(deltaTime);
        }

        /// <summary>
        /// Экипирует новое оружие, пересоздаёт его визуал в руке и инициализирует хитбокс.
        /// </summary>
        /// <param name="config">Конфигурация оружия (или <see langword="null"/> для снятия).</param>
        public void EquipWeapon(WeaponConfig config)
        {
            CancelAttack();
            _weaponControl?.Equip(config);
            SpawnWeaponView(config);
        }

        /// <summary>
        /// Пытается выполнить атаку указанной категории с учётом состояния сущности, окна комбо и выносливости.
        /// </summary>
        /// <param name="category">Категория атаки (лёгкая или тяжёлая).</param>
        /// <param name="isGrounded">Находится ли сущность на земле.</param>
        /// <param name="isDodging">Выполняет ли сущность уклонение (перекат).</param>
        /// <returns><see langword="true"/>, если атака успешно запущена; иначе — <see langword="false"/>.</returns>
        public bool TryAttack(AttackCategory category, bool isGrounded, bool isDodging)
        {
            if (_weaponControl == null || !_weaponControl.HasWeapon || _stats == null || _staminaControl == null)
                return false;

            if (_weaponControl.IsAttacking && !CanChainCombo(category))
                return false;

            // 1. Контекстная атака в прыжке (только лёгкая)
            if (!isGrounded && category == AttackCategory.Light && _weaponControl.JumpAttack != null)
            {
                AttackData jumpAttack = _weaponControl.JumpAttack;
                if (!_staminaControl.TryConsumeActionStamina(jumpAttack.StaminaCost))
                    return false;

                if (!TryStartAttackClip(jumpAttack))
                    return false;

                _weaponControl.StartJumpAttack(_stats.Strength);
                return true;
            }

            // 2. Контекстная атака из переката (только лёгкая)
            if (isDodging && category == AttackCategory.Light && _weaponControl.DodgeAttack != null)
            {
                AttackData dodgeAttack = _weaponControl.DodgeAttack;
                if (!_staminaControl.TryConsumeActionStamina(dodgeAttack.StaminaCost))
                    return false;

                if (!TryStartAttackClip(dodgeAttack))
                    return false;

                _weaponControl.StartDodgeAttack(_stats.Strength);
                return true;
            }

            // 3. Обычная комбо-атака (лёгкая или тяжёлая)
            AttackData nextComboAttack = _weaponControl.PeekComboAttack(category);
            if (nextComboAttack == null)
                return false;

            if (!_staminaControl.TryConsumeActionStamina(nextComboAttack.StaminaCost))
                return false;

            if (!TryStartAttackClip(nextComboAttack))
                return false;

            _weaponControl.StartComboAttack(category, _stats.Strength);
            return true;
        }

        /// <summary>
        /// Принудительно прерывает текущую атаку и выключает хитбокс (при уклонении или получении урона).
        /// </summary>
        public void CancelAttack()
        {
            _activeSlotHash = 0;
            OnAttackHitboxDisable();
            _weaponControl?.EndAttack();
        }

        /// <summary>
        /// Вызывается из <see cref="AttackStateBehaviour"/> при выходе аниматора из состояния атаки.
        /// </summary>
        /// <param name="exitedStateHash">Хэш завершённого состояния аниматора.</param>
        public void NotifyAttackStateExited(int exitedStateHash)
        {
            if (_activeSlotHash != 0 && exitedStateHash == _activeSlotHash)
            {
                _activeSlotHash = 0;
                OnAttackEnd();
            }
        }

        /// <summary>
        /// Animation Event: включает хитбокс оружия ближнего боя в начале активной фазы удара.
        /// </summary>
        [GameAnimationEvent(
            AnimationEventCategory.Combat,
            "Включить хитбокс оружия",
            "Активирует триггер нанесения урона на оружии. Ставить в момент начала опасного замаха.")]

        public void OnAttackHitboxEnable()
        {
            if (_currentWeaponView != null && _currentWeaponView.Hitbox != null)
            {
                _currentWeaponView.Hitbox.Activate();
            }
        }

        /// <summary>
        /// Animation Event: выключает хитбокс оружия ближнего боя по завершении активной фазы удара.
        /// </summary>
        [GameAnimationEvent(
            AnimationEventCategory.Combat,
            "Выключить хитбокс оружия",
            "Отключает триггер нанесения урона. Ставить сразу после прохождения основной дуги удара.")]
        public void OnAttackHitboxDisable()
        {
            if (_currentWeaponView != null && _currentWeaponView.Hitbox != null)
            {
                _currentWeaponView.Hitbox.Deactivate();
            }
        }

        /// <summary>
        /// Animation Event: выпускает снаряд при дальней атаке (лук, огненный шар).
        /// </summary>
        [GameAnimationEvent(
            AnimationEventCategory.Combat,
            "Выстрел / выпуск снаряда",
            "Создаёт и запускает снаряд (стрелу или заклинание). Ставить в момент отпускания тетивы или выброса руки.")]
        public void OnAttackShoot()
        {
            if (_weaponControl == null || _weaponControl.CurrentAttack == null)
                return;

            Projectile projectilePrefab = _weaponControl.CurrentAttack.ProjectilePrefab;
            if (projectilePrefab == null)
                return;

            Transform spawnPoint = _currentWeaponView != null && _currentWeaponView.FirePoint != null
                ? _currentWeaponView.FirePoint
                : (_defaultFirePoint != null ? _defaultFirePoint : transform);

            Vector3 shootDirection = transform.forward;
            shootDirection.y = 0f;
            if (shootDirection.sqrMagnitude > 0.0001f)
                shootDirection.Normalize();
            else
                shootDirection = Vector3.forward;

            Projectile projectileInstance = Instantiate(projectilePrefab, spawnPoint.position, Quaternion.LookRotation(shootDirection));
            HitData hitData = _weaponControl.CreateHitData(shootDirection);
            projectileInstance.Launch(in hitData, shootDirection, _attackerCollider);
        }

        /// <summary>
        /// Animation Event: завершает текущую фазу удара (окно комбо продолжает отсчитываться).
        /// </summary>
        [GameAnimationEvent(
            AnimationEventCategory.Combat,
            "Окончание атаки",
            "Завершает текущую атаку, сбрасывает блокировку действий и открывает окно для следующего удара в комбо. Ставить ближе к концу клипа.",
            false)]
        public void OnAttackEnd()
        {
            _activeSlotHash = 0;
            OnAttackHitboxDisable();
            _weaponControl?.EndAttack();
        }

        private void SpawnWeaponView(WeaponConfig config)
        {
            if (_currentWeaponView != null)
            {
                Destroy(_currentWeaponView.gameObject);
                _currentWeaponView = null;
            }

            if (config == null || config.WeaponPrefab == null || _weaponSocket == null)
                return;

            GameObject weaponInstance = Instantiate(config.WeaponPrefab, _weaponSocket);
            weaponInstance.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

            if (weaponInstance.TryGetComponent(out _currentWeaponView) && _currentWeaponView.Hitbox != null)
            {
                _currentWeaponView.Hitbox.Init(_weaponControl, transform, _attackerCollider);
            }
        }

        private bool TryStartAttackClip(AttackData attackData)
        {
            if (_overrideController == null || attackData == null || attackData.Animation.Clip == null)
                return false;

            AttackAnimationData animationData = attackData.Animation;

            if (_useSlotA && _attackSlotAClip != null)
            {
                _overrideController[_attackSlotAClip] = animationData.Clip;
                _activeSlotHash = AnimatorParams.AttackSlotA;
                _animator.CrossFadeInFixedTime(_activeSlotHash, animationData.TransitionDuration, 0, 0f, animationData.TransitionOffset);
                _useSlotA = false;
                return true;
            }

            if (!_useSlotA && _attackSlotBClip != null)
            {
                _overrideController[_attackSlotBClip] = animationData.Clip;
                _activeSlotHash = AnimatorParams.AttackSlotB;
                _animator.CrossFadeInFixedTime(_activeSlotHash, animationData.TransitionDuration, 0, 0f, animationData.TransitionOffset);
                _useSlotA = true;
                return true;
            }

            return false;
        }

        private bool CanChainCombo(AttackCategory requestedCategory)
        {
            if (_weaponControl.ActiveComboCategory != requestedCategory)
                return false;

            if (_animator.IsInTransition(0))
                return false;

            AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.shortNameHash != _activeSlotHash)
                return false;

            float requiredNormalizedTime = _weaponControl.CurrentAttack != null
                ? _weaponControl.CurrentAttack.Animation.ComboWindowStart
                : DefaultComboWindowNormalizedTime;

            return stateInfo.normalizedTime >= requiredNormalizedTime;
        }

        private bool CheckValidRef()
        {
            return
                this.CheckComponentInChildren(ref _animator) &
                this.CheckComponent(ref _attackerCollider);
        }
    }
}