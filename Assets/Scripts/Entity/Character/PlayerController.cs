using Game.Camera;
using Game.Entity;
//using Game.Utils;
using Game.Weapon;
using Reflex.Attributes;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Character
{
    /// <summary>
    /// Контроллер игрового персонажа: считывает ввод игрока через <see cref="InputSystem"/>,
    /// управляет захватом целей и передаёт команды в <see cref="EntityController"/>.
    /// </summary>
    [RequireComponent(typeof(TargetSelector))]
    public class PlayerController : EntityController
    {
        [Header("Ссылки на модули игрока")]
        [SerializeField] private TargetSelector _targetSelector;

        [Header("Настройки управления игрока")]
        [Tooltip("Скорость плавного разгона и разворота (6–10 — оптимально).")]
        [Range(3f, 25f)][SerializeField] private float _inputSmoothSpeed = 8f;

        [Tooltip("Скорость плавного торможения при отпускании клавиш (15–30 — оптимально).")]
        [Range(5f, 40f)][SerializeField] private float _inputStopSpeed = 20f;

        private IsometricCameraController _cameraController;
        private Transform _cameraTransform;

        private bool _jumpPressed;
        private bool _walkPressed;
        private bool _sprintPressed;
        private bool _dodgePressed;

        private AttackCategory? _requestedAttack;

        private Vector2 _rawMoveInput;
        private Vector2 _smoothedMoveInput;

        /// <summary>
        /// Внедряет контроллер изометрической камеры сцены через DI.
        /// </summary>
        /// <param name="cameraController">Контроллер камеры на сцене.</param>
        [Inject]
        public void Init(IsometricCameraController cameraController)
        {
            _cameraController = cameraController;
            if (_cameraController != null)
            {
                _cameraTransform = _cameraController.transform;
            }
        }

        /// <inheritdoc />
        protected override void Start()
        {
            base.Start();
            if (!enabled)
                return;

            _cameraController.SetTarget(transform, _targetSelector);
        }

        /// <inheritdoc />
        protected override void Update()
        {
            if (_rawMoveInput.sqrMagnitude < 0.001f)
            {
                _smoothedMoveInput = Vector2.MoveTowards(_smoothedMoveInput, Vector2.zero, _inputStopSpeed * Time.deltaTime);
            }
            else
            {
                Vector2 targetDirection = _rawMoveInput.normalized;

                if (_smoothedMoveInput.sqrMagnitude < 0.01f || Vector2.Dot(_smoothedMoveInput.normalized, targetDirection) < -0.5f)
                {
                    _smoothedMoveInput = targetDirection;
                }
                else
                {
                    Vector2 nextInput = Vector2.MoveTowards(_smoothedMoveInput, targetDirection, _inputSmoothSpeed * Time.deltaTime);
                    _smoothedMoveInput = nextInput.sqrMagnitude > 0.001f ? nextInput.normalized : targetDirection;
                }
            }

            base.Update();
        }

        /// <inheritdoc />
        protected override bool CheckValidRef()
        {
            return
                base.CheckValidRef() &
                this.CheckComponent(ref _targetSelector) &
                this.CheckReference(_cameraController);
        }

        private void OnMove(InputValue value) => _rawMoveInput = value.Get<Vector2>();
        private void OnJump(InputValue value) { if (value.isPressed) _jumpPressed = true; }
        private void OnWalk(InputValue value) => _walkPressed = value.isPressed;
        private void OnSprint(InputValue value) { if (value.isPressed) _sprintPressed = !_sprintPressed; }
        private void OnLook(InputValue value) => _cameraController.SetLookInput(value.Get<Vector2>());
        private void OnDodge(InputValue value) { if (value.isPressed) _dodgePressed = true; }

        private void OnLockTarget(InputValue value)
        {
            if (value.isPressed)
                _targetSelector.ToggleLock();
        }

        private void OnTargetLeft(InputValue value)
        {
            if (value.isPressed)
                _targetSelector.SwitchTarget(-1);
        }

        private void OnTargetRight(InputValue value)
        {
            if (value.isPressed)
                _targetSelector.SwitchTarget(1);
        }

        private void OnLightAttack(InputValue value)
        {
            if (value.isPressed)
                _requestedAttack = AttackCategory.Light;
        }

        private void OnHeavyAttack(InputValue value)
        {
            if (value.isPressed)
                _requestedAttack = AttackCategory.Heavy;
        }

        /// <inheritdoc />
        protected override Vector3 GetMoveDirection()
        {
            if (_smoothedMoveInput.sqrMagnitude < 0.001f)
                return Vector3.zero;

            Vector3 forward = _cameraTransform.forward;
            Vector3 right = _cameraTransform.right;
            forward.y = 0f;
            right.y = 0f;

            Vector3 rawDirection = forward.normalized * _smoothedMoveInput.y + right.normalized * _smoothedMoveInput.x;
            return Vector3.ClampMagnitude(rawDirection, 1f);
        }

        /// <inheritdoc />
        protected override bool ConsumeJumpInput()
        {
            if (!_jumpPressed)
                return false;

            _jumpPressed = false;
            return true;
        }

        /// <inheritdoc />
        protected override bool ConsumeWalkingInput() => _walkPressed;

        /// <inheritdoc />
        protected override bool ConsumeSprintingInput() => _sprintPressed;

        /// <inheritdoc />
        protected override bool IsBattleModeRequested() => _targetSelector != null && _targetSelector.HasTarget;

        /// <inheritdoc />
        protected override Vector3? GetTargetPosition()
        {
            if (_targetSelector != null && _targetSelector.HasTarget)
                return _targetSelector.CurrentTarget.AimPosition;

            return null;
        }

        /// <inheritdoc />
        protected override Vector3? GetFreeLookDirection()
        {
            if (_cameraController != null && _cameraController.HasLookInput)
                return _cameraController.LookDirection;

            return null;
        }

        /// <inheritdoc />
        protected override bool HasMoveInput() => _rawMoveInput.sqrMagnitude > 0.01f;

        /// <inheritdoc />
        protected override bool ConsumeDodgeInput()
        {
            if (!_dodgePressed)
                return false;

            _dodgePressed = false;
            return true;
        }

        /// <inheritdoc />
        protected override AttackCategory? ConsumeAttackInput()
        {
            if (!_requestedAttack.HasValue)
                return null;

            AttackCategory? attack = _requestedAttack;
            _requestedAttack = null;
            return attack;
        }
    }
}
