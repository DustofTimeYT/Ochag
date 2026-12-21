using DG.Tweening;
using Game.Combat;
using Game.Utils;
using Reflex.Attributes;
using UnityEngine;

namespace Game.Props
{
    /// <summary>
    /// Неубиваемое тренировочное пугало для проверки урона, брони, всплывающих цифр,
    /// хитбоксов, снарядов и таргет-лока.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(Rigidbody))]
    public class TrainingDummy : MonoBehaviour, IDamageable
    {
        private const int MinGuaranteedDamage = 0;

        [Header("Обязательные ссылки")]
        [SerializeField] private Rigidbody _rigidbody;

        [Header("Параметры защиты")]
        [Tooltip("Показатель брони пугала, вычитаемый из входящего урона.")]
        [Min(0)][SerializeField] private int _armor;

        [Header("Точка появления цифр урона")]
        [Tooltip("Точка спавна цифр урона (если не задана — используется позиция пугала со смещением вверх).")]
        [SerializeField] private Transform _popupOrigin;

        [SerializeField] private Vector3 _fallbackPopupOffset = new Vector3(0f, 1.6f, 0f);

        [Header("Визуальный отклик при попадании (DOTween)")]
        [Tooltip("Трансформ визуальной модели пугала для покачивания при ударе (если не задан — используется текущий трансформ).")]
        [SerializeField] private Transform _visualRoot;

        [Tooltip("Сила углового отклонения при ударе (градусы).")]
        [Range(0f, 45f)][SerializeField] private float _punchAngle = 14f;

        [Tooltip("Длительность анимации покачивания (сек).")]
        [Range(0.05f, 1f)][SerializeField] private float _punchDuration = 0.3f;

        [Header("Отладка")]
        [Tooltip("Выводить ли подробную информацию о каждом попадании в консоль.")]
        [SerializeField] private bool _logHits = true;

        private IDamagePopupService _damagePopupService;
        private Quaternion _initialVisualRotation;
        private Tween _punchTween;

        /// <summary>
        /// Внедряет сервис отображения всплывающих цифр урона через DI.
        /// </summary>
        /// <param name="damagePopupService">Сервис всплывающих цифр урона.</param>
        [Inject]
        public void Init(IDamagePopupService damagePopupService)
        {
            _damagePopupService = damagePopupService;
        }

        private void Awake()
        {
            if (!this.CheckComponent(ref _rigidbody))
            {
                enabled = false;
                return;
            }

            _rigidbody.isKinematic = true;
            _rigidbody.useGravity = false;

            if (_visualRoot == null)
            {
                _visualRoot = transform;
            }

            _initialVisualRotation = _visualRoot.localRotation;
        }

        private void OnDestroy()
        {
            _punchTween?.Kill();
        }

        /// <inheritdoc />
        public void TakeHit(in HitData hit)
        {
            int finalDamage = Mathf.Max(hit.Damage - _armor, MinGuaranteedDamage);

            Vector3 popupPosition = _popupOrigin != null
                ? _popupOrigin.position
                : transform.position + _fallbackPopupOffset;

            _damagePopupService?.ShowDamage(finalDamage, popupPosition);

            if (_logHits)
            {
                LogHit(in hit, finalDamage);
            }

            PlayHitPunch(hit.HitDirection);
        }

        private void LogHit(in HitData hit, int finalDamage)
        {
            string effectsSummary = "нет";
            if (hit.Effects != null && hit.Effects.Count > 0)
            {
                string[] effectNames = new string[hit.Effects.Count];
                for (int i = 0; i < hit.Effects.Count; i++)
                {
                    effectNames[i] = hit.Effects[i] != null ? hit.Effects[i].name : "null";
                }

                effectsSummary = string.Join(", ", effectNames);
            }

            Debug.Log(
                $"[{nameof(TrainingDummy)}: {name}] Входящий урон: {hit.Damage} | Броня: {_armor} | Итоговый урон: {finalDamage} | Направление: {hit.HitDirection} | Эффекты: {effectsSummary}",
                this);
        }

        private void PlayHitPunch(Vector3 hitDirection)
        {
            if (_punchAngle <= 0f || _punchDuration <= 0f)
                return;

            Vector3 flatDirection = hitDirection;
            flatDirection.y = 0f;
            if (flatDirection.sqrMagnitude < 0.0001f)
            {
                flatDirection = -transform.forward;
            }
            else
            {
                flatDirection.Normalize();
            }

            _punchTween?.Kill();
            _visualRoot.localRotation = _initialVisualRotation;

            Vector3 localDirection = _visualRoot.parent != null
                ? _visualRoot.parent.InverseTransformDirection(flatDirection)
                : flatDirection;

            Vector3 punchEuler = new Vector3(localDirection.z, 0f, -localDirection.x) * _punchAngle;
            _punchTween = _visualRoot.DOPunchRotation(punchEuler, _punchDuration, vibrato: 6, elasticity: 0.5f);
        }
    }
}
