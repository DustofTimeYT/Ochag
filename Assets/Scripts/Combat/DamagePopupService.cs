using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Сервис и объектный пул для отображения всплывающих цифр урона в мировом пространстве.
    /// </summary>
    public class DamagePopupService : MonoBehaviour, IDamagePopupService
    {
        [Header("Настройки пула")]
        [Tooltip("Префаб всплывающей цифры урона с компонентом DamagePopup.")]
        [SerializeField] private DamagePopup _popupPrefab;

        [Tooltip("Начальное количество экземпляров в пуле при старте сцены.")]
        [Min(1)][SerializeField] private int _initialPoolSize = 15;

        [Header("Камера")]
        [Tooltip("Главная камера сцены для выравнивания текста (если не задана — используется Camera.main).")]
        [SerializeField] private UnityEngine.Camera _targetCamera;

        private readonly Stack<DamagePopup> _availablePopups = new();
        private Transform _cameraTransform;

        private void Awake()
        {
            if (_popupPrefab == null)
            {
                Debug.LogError($"Не назначен префаб {nameof(DamagePopup)} в {nameof(DamagePopupService)}!", this);
                enabled = false;
                return;
            }

            if (_targetCamera == null)
            {
                _targetCamera = UnityEngine.Camera.main;
            }

            if (_targetCamera != null)
            {
                _cameraTransform = _targetCamera.transform;
            }

            WarmupPool();
        }

        /// <inheritdoc />
        public void ShowDamage(int damage, Vector3 worldPosition)
        {
            if (_popupPrefab == null)
                return;

            DamagePopup popup = _availablePopups.Count > 0
                ? _availablePopups.Pop()
                : CreatePopupInstance();

            Quaternion cameraRotation = _cameraTransform != null
                ? _cameraTransform.rotation
                : Quaternion.identity;

            popup.Play(damage, worldPosition, cameraRotation, ReturnToPool);
        }

        private void WarmupPool()
        {
            for (int i = 0; i < _initialPoolSize; i++)
            {
                DamagePopup popup = CreatePopupInstance();
                popup.gameObject.SetActive(false);
                _availablePopups.Push(popup);
            }
        }

        private DamagePopup CreatePopupInstance()
        {
            DamagePopup popup = Instantiate(_popupPrefab, transform);
            return popup;
        }

        private void ReturnToPool(DamagePopup popup)
        {
            if (popup != null)
            {
                _availablePopups.Push(popup);
            }
        }
    }
}
