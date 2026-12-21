using System;
using DG.Tweening;
using Game.Utils;
using TMPro;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Всплывающий 3D-текст нанесённого урона в мировом пространстве (анимация через DOTween).
    /// </summary>
    [RequireComponent(typeof(TextMeshPro))]
    public class DamagePopup : MonoBehaviour
    {
        [Header("Ссылки")]
        [SerializeField] private TextMeshPro _textMesh;

        [Header("Настройки анимации")]
        [Tooltip("Общая длительность жизни цифры урона (сек).")]
        [Min(0.1f)][SerializeField] private float _duration = 0.75f;

        [Tooltip("Высота всплытия текста вверх (м).")]
        [SerializeField] private float _floatHeight = 1.2f;

        [Tooltip("Максимальный случайный разброс по горизонтали при появлении (м).")]
        [Range(0f, 1f)][SerializeField] private float _horizontalSpread = 0.35f;

        [Tooltip("Доля длительности (0..1), с которой начинается растворение текста.")]
        [Range(0.1f, 0.9f)][SerializeField] private float _fadeStartNormalized = 0.45f;

        [Header("Цвета")]
        [SerializeField] private Color _normalDamageColor = Color.white;
        [SerializeField] private Color _blockedDamageColor = new Color(0.65f, 0.65f, 0.65f, 1f);

        private Sequence _activeSequence;

        private void Awake()
        {
            if (!this.CheckComponent(ref _textMesh))
            {
                enabled = false;
            }
        }

        private void OnDestroy()
        {
            _activeSequence?.Kill();
        }

        /// <summary>
        /// Запускает отображение цифры урона в заданной позиции и ориентации камеры.
        /// </summary>
        /// <param name="damage">Итоговый нанесённый урон.</param>
        /// <param name="worldPosition">Стартовая мировая позиция.</param>
        /// <param name="cameraRotation">Ориентация изометрической камеры для выравнивания текста.</param>
        /// <param name="onCompleted">Обратный вызов по завершении анимации для возврата в пул.</param>
        public void Play(int damage, Vector3 worldPosition, Quaternion cameraRotation, Action<DamagePopup> onCompleted)
        {
            _activeSequence?.Kill();

            float randomOffsetX = UnityEngine.Random.Range(-_horizontalSpread, _horizontalSpread);
            Vector3 startPosition = worldPosition + new Vector3(randomOffsetX, 0f, 0f);
            Vector3 endPosition = startPosition + new Vector3(randomOffsetX * 0.4f, _floatHeight, 0f);

            transform.SetPositionAndRotation(startPosition, cameraRotation);

            _textMesh.text = damage.ToString();
            _textMesh.color = damage > 0 ? _normalDamageColor : _blockedDamageColor;

            gameObject.SetActive(true);

            float fadeDelay = _duration * _fadeStartNormalized;
            float fadeDuration = _duration - fadeDelay;

            _activeSequence = DOTween.Sequence()
                .Append(transform.DOMove(endPosition, _duration).SetEase(Ease.OutCubic))
                .Insert(fadeDelay, DOTween.ToAlpha(
                    () => _textMesh.color,
                    updatedColor => _textMesh.color = updatedColor,
                    0f,
                    fadeDuration))
                .OnComplete(() =>
                {
                    gameObject.SetActive(false);
                    onCompleted?.Invoke(this);
                });
        }
    }
}
