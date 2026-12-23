using Game.Combat;
using AnimationEventNotifies;
using Game.Weapon;
using Reflex.Attributes;
using UnityEngine;
using Game.Utils;

namespace Game.Entity
{
    /// <summary>
    /// Абстрактный базовый контроллер физических действий, передвижения и боя сущностей.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public abstract class EntityController : MonoBehaviour, IDamageable
    {
        [Header("Ссылки на компоненты")]
        [SerializeField] protected Animator _animator;
        [SerializeField] protected CharacterController _characterController;
        [SerializeField] protected EntityWeaponController _weaponController;

        [Header("Настройки физики")]
        [SerializeField] private float _gravity = -20f;

        [Header("Настройки управления")]
        [Range(1f, 50f)][SerializeField] private float _rotationSpeed = 10f;

        [Header("Настройки проверки земли")]
        [Tooltip("Слои поверхностей, от которых сущность может отталкиваться при прыжке.")]
        [SerializeField] private LayerMask _groundLayer = ~0;

        [Tooltip("Радиус сферы проверки касания земли.")]
        [SerializeField] private float _checkRadius = 0.25f;

        [Tooltip("Вертикальное смещение сферы проверки земли относительно нижней точки коллайдера.")]
        [Range(-0.5f, 0.5f)][SerializeField] private float _groundCheckOffset = 0.05f;

        /// <summary>
        /// Контракт управления параметрами передвижения и спринтом.
        /// </summary>
        protected IMoveControl MoveControl { get; private set; }

        /// <summary>
        /// Контракт управления боевым режимом.
        /// </summary>
        protected IBattleModeControl BattleModeControl { get; private set; }

        /// <summary>
        /// Контракт управления уклонением (перекатом).
        /// </summary>
        protected IDodgeControl DodgeControl { get; private set; }

        /// <summary>
        /// Контракт чтения характеристик сущности.
        /// </summary>
        protected IStatsReadonly Stats { get; private set; }

        /// <summary>
        /// Контракт изменения здоровья сущности.
        /// </summary>
        protected IHealthControl HealthControl { get; private set; }

        private float _verticalVelocity;
        private bool _isPreparingJump;
        private bool _isRawGrounded;

        private bool _isBattleMode;
        private bool _isDodging;
        private float _dodgeTimer;
        private float _dodgeCooldownTimer;
        private Vector3 _dodgeDirection;

        /// <summary>
        /// Внедряет контракты управления и чтения состояния сущности через DI.
        /// </summary>
        /// <param name="moveControl">Контракт передвижения и спринта.</param>
        /// <param name="battleModeControl">Контракт боевого режима.</param>
        /// <param name="dodgeControl">Контракт уклонения.</param>
        /// <param name="stats">Контракт чтения характеристик.</param>
        /// <param name="healthControl">Контракт получения урона и лечения.</param>
        [Inject]
        public void Init(
            IMoveControl moveControl,
            IBattleModeControl battleModeControl,
            IDodgeControl dodgeControl,
            IStatsReadonly stats,
            IHealthControl healthControl)
        {
            MoveControl = moveControl;
            BattleModeControl = battleModeControl;
            DodgeControl = dodgeControl;
            Stats = stats;
            HealthControl = healthControl;
        }

        /// <summary>
        /// Валидирует обязательные компоненты и внедрённые зависимости перед началом работы контроллера.
        /// </summary>
        protected virtual void Start()
        {
            if (!CheckValidRef())
            {
                enabled = false;
            }
        }

        /// <summary>
        /// Обновляет таймеры моделей, боевые состояния и физическое перемещение в каждом кадре.
        /// </summary>
        protected virtual void Update()
        {
            Locomotion();
        }

        /// <summary>
        /// Проверяет наличие всех обязательных компонентов и DI-зависимостей сущности.
        /// </summary>
        /// <returns><see langword="true"/>, если все ссылки валидны; иначе — <see langword="false"/>.</returns>
        protected virtual bool CheckValidRef()
        {
            return
                this.CheckComponentInChildren(ref _animator) &
                this.CheckComponent(ref _characterController) &
                this.CheckReference(MoveControl);
        }


        private void Locomotion()
        {
            if (MoveControl == null)
                return;

            UpdateBattleMode();

            if (_dodgeCooldownTimer > 0f)
                _dodgeCooldownTimer -= Time.deltaTime;

            if (UpdateDodge())
                return;

            if (UpdateAttack())
                return;

            Move();
            Jump();
        }

        private void UpdateBattleMode()
        {
            bool requested = IsBattleModeRequested();
            if (_isBattleMode == requested)
                return;

            _isBattleMode = requested;
            _animator.SetBool(AnimatorParams.BattleMode, _isBattleMode);
            BattleModeControl?.SetBattleMode(_isBattleMode);
        }

        private bool UpdateDodge()
        {
            if (DodgeControl == null)
                return false;

            if (_isDodging)
            {
                _dodgeTimer -= Time.deltaTime;

                float dodgeSpeed = DodgeControl.DodgeDuration > 0f
                    ? DodgeControl.DodgeDistance / DodgeControl.DodgeDuration
                    : 0f;

                Vector3 movement = _dodgeDirection * dodgeSpeed;
                movement.y = _verticalVelocity;
                _characterController.Move(movement * Time.deltaTime);

                _verticalVelocity += _gravity * Time.deltaTime;

                if (_dodgeTimer <= 0f)
                {
                    _isDodging = false;
                    DodgeControl.SetDodging(false);
                    _dodgeCooldownTimer = DodgeControl.DodgeCooldown;
                }

                return true;
            }

            if (_isRawGrounded && !_isPreparingJump && _dodgeCooldownTimer <= 0f && ConsumeDodgeInput())
            {
                if (DodgeControl.TryStartDodge())
                {
                    _weaponController?.CancelAttack();

                    Vector3 inputDirection = GetMoveDirection();
                    if (inputDirection.sqrMagnitude > 0.01f)
                    {
                        _dodgeDirection = inputDirection.normalized;
                    }
                    else
                    {
                        Vector3 forward = transform.forward;
                        forward.y = 0f;
                        _dodgeDirection = forward.sqrMagnitude > 0.001f ? forward.normalized : Vector3.forward;
                    }

                    transform.rotation = Quaternion.LookRotation(_dodgeDirection);

                    _isDodging = true;
                    _dodgeTimer = DodgeControl.DodgeDuration;
                    DodgeControl.SetDodging(true);

                    _animator.SetBool(AnimatorParams.Sprint, false);
                    _animator.SetTrigger(AnimatorParams.Dodge);
                    return true;
                }
            }

            return false;
        }

        private bool UpdateAttack()
        {
            if (_weaponController == null)
                return false;

            AttackCategory? requestedAttack = ConsumeAttackInput();
            if (requestedAttack.HasValue)
            {
                _weaponController.TryAttack(requestedAttack.Value, _isRawGrounded, _isDodging);
            }

            return _weaponController.IsAttacking;
        }

        private bool GroundCheck()
        {
            return Physics.CheckSphere(
                GetGroundCheckPosition(),
                _checkRadius,
                _groundLayer,
                QueryTriggerInteraction.Ignore);
        }

        private Vector3 GetGroundCheckPosition()
        {
            float bottomY = _characterController.center.y - (_characterController.height * 0.5f) + _checkRadius - _groundCheckOffset;
            return transform.position + new Vector3(_characterController.center.x, bottomY, _characterController.center.z);
        }

        private void OnDrawGizmosSelected()
        {
            if (_characterController == null)
                _characterController = GetComponent<CharacterController>();
            if (_characterController == null)
                return;

            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(GetGroundCheckPosition(), _checkRadius);
        }

        private void Jump()
        {
            _isRawGrounded = GroundCheck();

            if (_isRawGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }

            if (_isRawGrounded && ConsumeJumpInput() && !_isPreparingJump)
            {
                _isPreparingJump = true;
                _animator.SetTrigger(AnimatorParams.Jump);
            }

            _animator.SetBool(AnimatorParams.IsGrounded, _isRawGrounded);
            _verticalVelocity += _gravity * Time.deltaTime;
        }

        /// <summary>
        /// Вызывается через Animation Event в кадре отрыва ног от земли.
        /// </summary>
        [GameAnimationEvent(
            AnimationEventCategory.Movement,
            "Отрыв от земли в прыжке",
            "Придаёт персонажу вертикальный импульс прыжка. Ставить после фазы приседания-замаха в клипе прыжка.",
            false)]

        public void OnJumpTakeoff()
        {
            if (!_isPreparingJump)
                return;

            _isPreparingJump = false;
            _verticalVelocity = Mathf.Sqrt(MoveControl.MaxJumpHeight * -2f * _gravity);
        }

        private void Move()
        {
            Vector3 moveDirection = GetMoveDirection();

            if (_isPreparingJump)
                return;

            if (ConsumeSprintingInput() && moveDirection.sqrMagnitude > 0.01f)
            {
                if (MoveControl.TrySprint(Time.deltaTime))
                {
                    _animator.SetBool(AnimatorParams.Sprint, true);
                    Move(MoveControl.MaxSprintingSpeed, moveDirection, 1f, true);
                    return;
                }
            }

            _animator.SetBool(AnimatorParams.Sprint, false);

            if (ConsumeWalkingInput())
            {
                Move(MoveControl.MaxWalkingSpeed, moveDirection, 0.2f, false);
            }
            else
            {
                Move(MoveControl.MaxRunningSpeed, moveDirection, 1f, false);
            }
        }

        private void Move(float speed, Vector3 moveDirection, float stateMultiplier, bool isSprinting)
        {
            Vector3? targetPosition = GetTargetPosition();
            Vector3? freeLookDirection = GetFreeLookDirection();

            if (moveDirection.magnitude < 0.08f)
            {
                moveDirection = Vector3.zero;
            }

            if (_isBattleMode && targetPosition.HasValue && !isSprinting)
            {
                Vector3 toTarget = targetPosition.Value - transform.position;
                toTarget.y = 0f;
                if (toTarget.sqrMagnitude > 0.001f)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(toTarget);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
                }

                Vector3 localDirection = transform.InverseTransformDirection(moveDirection) * stateMultiplier;
                _animator.SetFloat(AnimatorParams.Horizontal, localDirection.x);
                _animator.SetFloat(AnimatorParams.Vertical, localDirection.z);
            }
            else if (!_isBattleMode && freeLookDirection.HasValue && !isSprinting)
            {
                Vector3 flatLook = freeLookDirection.Value;
                flatLook.y = 0f;
                if (flatLook.sqrMagnitude > 0.001f)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(flatLook);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
                }

                Vector3 localDirection = transform.InverseTransformDirection(moveDirection) * stateMultiplier;
                _animator.SetFloat(AnimatorParams.Horizontal, localDirection.x);
                _animator.SetFloat(AnimatorParams.Vertical, localDirection.z);
            }
            else
            {
                float animationSpeed = isSprinting ? 1f : moveDirection.magnitude * stateMultiplier;
                _animator.SetFloat(AnimatorParams.Horizontal, animationSpeed);
                _animator.SetFloat(AnimatorParams.Vertical, 0f);

                if (moveDirection.sqrMagnitude > 0.01f)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
                }
            }

            Vector3 movement = moveDirection * speed;
            movement.y = _verticalVelocity;
            _characterController.Move(movement * Time.deltaTime);
        }


        /// <inheritdoc />
        public virtual void TakeHit(in HitData hit)
        {
            _weaponController?.CancelAttack();
            HealthControl?.ApplyDamage(hit.Damage);
        }

        /// <summary>
        /// Возвращает нормализованное направление движения сущности в мировых координатах.
        /// </summary>
        /// <returns>Вектор направления движения в диапазоне [-1; 1].</returns>
        protected abstract Vector3 GetMoveDirection();

        /// <summary>
        /// Подтверждает запрос на выполнение прыжка от класса-наследника.
        /// </summary>
        /// <returns><see langword="true"/>, если нужно начать прыжок; иначе — <see langword="false"/>.</returns>
        protected virtual bool ConsumeJumpInput() => false;

        /// <summary>
        /// Определяет, активен ли режим шага в текущем кадре.
        /// </summary>
        /// <returns><see langword="true"/>, если сущность должна идти шагом; иначе — <see langword="false"/>.</returns>
        protected virtual bool ConsumeWalkingInput() => false;

        /// <summary>
        /// Определяет, активен ли запрос на спринт в текущем кадре.
        /// </summary>
        /// <returns><see langword="true"/>, если сущность должна спринтовать; иначе — <see langword="false"/>.</returns>
        protected virtual bool ConsumeSprintingInput() => false;

        /// <summary>
        /// Определяет, должна ли сущность находиться в боевом режиме.
        /// </summary>
        /// <returns><see langword="true"/>, если боевой режим активен; иначе — <see langword="false"/>.</returns>
        protected virtual bool IsBattleModeRequested() => false;

        /// <summary>
        /// Возвращает мировую позицию текущей захваченной цели (если цель есть).
        /// </summary>
        /// <returns>Мировая позиция цели или <see langword="null"/>, если цель не выбрана.</returns>
        protected virtual Vector3? GetTargetPosition() => null;

        /// <summary>
        /// Возвращает направление свободного осмотра вне боевого режима (используется игроком при смещении камеры).
        /// </summary>
        /// <returns>Вектор направления взгляда или <see langword="null"/>, если свободный осмотр не активен.</returns>
        protected virtual Vector3? GetFreeLookDirection() => null;

        /// <summary>
        /// Указывает, подаётся ли в данный момент активный ввод движения.
        /// </summary>
        /// <returns><see langword="true"/>, если есть активный ввод движения; иначе — <see langword="false"/>.</returns>
        protected virtual bool HasMoveInput() => GetMoveDirection().sqrMagnitude > 0.01f;

        /// <summary>
        /// Подтверждает запрос на выполнение уклонения (переката) от класса-наследника.
        /// </summary>
        /// <returns><see langword="true"/>, если нужно выполнить уклонение; иначе — <see langword="false"/>.</returns>
        protected virtual bool ConsumeDodgeInput() => false;

        /// <summary>
        /// Подтверждает запрос на выполнение атаки от класса-наследника.
        /// </summary>
        /// <returns>Категория запрошенной атаки или <see langword="null"/>, если атака не запрашивалась.</returns>
        protected virtual AttackCategory? ConsumeAttackInput() => null;

    }
}
