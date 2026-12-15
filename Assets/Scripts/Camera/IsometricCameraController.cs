using Game.Character;
using UnityEngine;

namespace Game.Camera
{
    /// <summary>
    /// Контроллер изометрической камеры: плавно следует за целью с учётом мёртвой зоны и автоцентровки,
    /// смещается при захвате противника и позволяет игроку осматриваться вокруг.
    /// </summary>
    public class IsometricCameraController : MonoBehaviour
    {
        [Header("Цель слежения")]
        [Tooltip("Трансформ персонажа, за которым следует камера.")]
        [SerializeField] private Transform _followTarget;

        [Tooltip("Селектор целей для смещения камеры в сторону захваченного противника.")]
        [SerializeField] private TargetSelector _targetSelector;

        [Header("Позиция и плавность")]
        [Tooltip("Базовое смещение камеры относительно персонажа (настраивается автоматически при старте, если оставить нулём).")]
        [SerializeField] private Vector3 _baseOffset;

        [Tooltip("Радиус мёртвой зоны (м), в пределах которого персонаж может двигаться без смещения камеры.")]
        [Range(0f, 3f)][SerializeField] private float _deadZoneRadius = 0.6f;

        [Tooltip("Задержка после остановки персонажа (сек), после которой камера мягко центрируется на нём.")]
        [Range(0f, 2f)][SerializeField] private float _recenterDelay = 0.35f;

        [Tooltip("Скорость плавного возврата якоря камеры в центр персонажа после остановки (м/с).")]
        [Range(0f, 10f)][SerializeField] private float _recenterSpeed = 2f;

        [Tooltip("Время сглаживания движения камеры (меньше — резче, больше — плавнее).")]
        [Range(0.02f, 0.5f)][SerializeField] private float _smoothTime = 0.15f;

        [Header("Осмотр и боевой фокус")]
        [Tooltip("Максимальная дистанция ручного смещения камеры стрелочками / правым стиком (м).")]
        [Range(0f, 10f)][SerializeField] private float _lookOffsetDistance = 3.5f;

        [Tooltip("Скорость реакции камеры на ручной ввод осмотра.")]
        [Range(1f, 20f)][SerializeField] private float _lookSmoothSpeed = 8f;

        [Tooltip("Доля смещения камеры в сторону захваченного врага (0 — строго на игроке, 0.5 — ровно посередине).")]
        [Range(0f, 0.5f)][SerializeField] private float _targetFocusWeight = 0.25f;

        private Vector2 _rawLookInput;
        private Vector3 _anchorPosition;
        private Vector3 _lastTargetPosition;
        private Vector3 _currentLookOffset;
        private Vector3 _currentVelocity;
        private float _idleTimer;

        /// <summary>
        /// Подаётся ли в данный момент ввод ручного осмотра (стрелочки / правый стик).
        /// </summary>
        public bool HasLookInput => _rawLookInput.sqrMagnitude >= 0.001f;

        /// <summary>
        /// Нормализованное направление осмотра в горизонтальной плоскости мира (XZ).
        /// </summary>
        public Vector3 LookDirection
        {
            get
            {
                if (!HasLookInput)
                    return Vector3.zero;

                Vector3 forward = transform.forward;
                Vector3 right = transform.right;
                forward.y = 0f;
                right.y = 0f;

                Vector3 worldDirection = forward.normalized * _rawLookInput.y + right.normalized * _rawLookInput.x;
                return worldDirection.sqrMagnitude > 0.0001f ? worldDirection.normalized : Vector3.zero;
            }
        }

        private void Awake()
        {
            if (_followTarget != null)
            {
                InitializeAnchor();
            }
        }

        /// <summary>
        /// Назначает цель слежения и селектор целей (используется спавнером после создания игрока).
        /// </summary>
        /// <param name="followTarget">Трансформ заспавненного персонажа.</param>
        /// <param name="targetSelector">Компонент захвата целей на персонаже.</param>
        public void SetTarget(Transform followTarget, TargetSelector targetSelector)
        {
            _followTarget = followTarget;
            _targetSelector = targetSelector;
            _currentVelocity = Vector3.zero;
            _currentLookOffset = Vector3.zero;

            if (_followTarget != null)
            {
                InitializeAnchor();
            }
        }

        private void InitializeAnchor()
        {
            _anchorPosition = _followTarget.position;
            _lastTargetPosition = _anchorPosition;

            if (_baseOffset == Vector3.zero)
            {
                _baseOffset = transform.position - _anchorPosition;
            }
        }


        private void LateUpdate()
        {
            if (_followTarget == null)
                return;

            UpdateAnchorPosition();

            Vector3 focusPoint;
            Vector3 desiredLookOffset;

            if (_targetSelector != null && _targetSelector.HasTarget)
            {
                Vector3 targetPosition = _targetSelector.CurrentTarget.AimPosition;
                targetPosition.y = _anchorPosition.y;
                focusPoint = Vector3.Lerp(_anchorPosition, targetPosition, _targetFocusWeight);
                desiredLookOffset = Vector3.zero;
            }
            else
            {
                focusPoint = _anchorPosition;
                desiredLookOffset = CalculateManualLookOffset();
            }

            _currentLookOffset = Vector3.Lerp(_currentLookOffset, desiredLookOffset, _lookSmoothSpeed * Time.deltaTime);

            Vector3 desiredPosition = focusPoint + _baseOffset + _currentLookOffset;
            transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref _currentVelocity, _smoothTime);
        }

        /// <summary>
        /// Устанавливает вектор направления ручного осмотра (от правого стика или стрелочек).
        /// </summary>
        /// <param name="lookInput">Нормализованный двумерный вектор ввода осмотра.</param>
        public void SetLookInput(Vector2 lookInput)
        {
            _rawLookInput = lookInput;
        }

        private void UpdateAnchorPosition()
        {
            Vector3 targetPosition = _followTarget.position;
            _anchorPosition.y = targetPosition.y;

            float targetMoveSqr = (targetPosition - _lastTargetPosition).sqrMagnitude;
            _lastTargetPosition = targetPosition;

            if (targetMoveSqr > 0.00001f)
            {
                _idleTimer = 0f;
            }
            else
            {
                _idleTimer += Time.deltaTime;
            }

            if (_deadZoneRadius <= 0f)
            {
                _anchorPosition.x = targetPosition.x;
                _anchorPosition.z = targetPosition.z;
                return;
            }

            Vector3 flatDelta = new Vector3(
                targetPosition.x - _anchorPosition.x,
                0f,
                targetPosition.z - _anchorPosition.z);

            float sqrDistance = flatDelta.sqrMagnitude;
            float sqrRadius = _deadZoneRadius * _deadZoneRadius;

            if (sqrDistance > sqrRadius)
            {
                float distance = Mathf.Sqrt(sqrDistance);
                Vector3 pullDirection = flatDelta / distance;
                Vector3 clampedAnchor = targetPosition - pullDirection * _deadZoneRadius;

                _anchorPosition.x = clampedAnchor.x;
                _anchorPosition.z = clampedAnchor.z;
            }
            else if (_recenterSpeed > 0f && _idleTimer >= _recenterDelay && sqrDistance > 0.0001f)
            {
                Vector3 nextAnchor = Vector3.MoveTowards(_anchorPosition, targetPosition, _recenterSpeed * Time.deltaTime);
                _anchorPosition.x = nextAnchor.x;
                _anchorPosition.z = nextAnchor.z;
            }
        }

        private Vector3 CalculateManualLookOffset()
        {
            if (!HasLookInput)
                return Vector3.zero;

            Vector3 forward = transform.forward;
            Vector3 right = transform.right;
            forward.y = 0f;
            right.y = 0f;

            Vector3 worldDirection = forward.normalized * _rawLookInput.y + right.normalized * _rawLookInput.x;
            return Vector3.ClampMagnitude(worldDirection, 1f) * _lookOffsetDistance;
        }

        private void OnDrawGizmosSelected()
        {
            if (_deadZoneRadius <= 0f)
                return;

            Vector3 center = Application.isPlaying ? _anchorPosition : (_followTarget != null ? _followTarget.position : transform.position);
            Gizmos.color = Color.cyan;

            const int segments = 32;
            float step = Mathf.PI * 2f / segments;

            for (int i = 0; i < segments; i++)
            {
                float angleA = i * step;
                float angleB = (i + 1) * step;

                Vector3 offsetA = new Vector3(Mathf.Cos(angleA) * _deadZoneRadius, 0f, Mathf.Sin(angleA) * _deadZoneRadius);
                Vector3 offsetB = new Vector3(Mathf.Cos(angleB) * _deadZoneRadius, 0f, Mathf.Sin(angleB) * _deadZoneRadius);

                Gizmos.DrawLine(center + offsetA, center + offsetB);
            }
        }
    }
}
