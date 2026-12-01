using UnityEngine;

/// <summary>
/// Базовый конфиг эффекта, накладываемого при попадании атаки (горение, замедление и т.д.).
/// </summary>
public abstract class AttackEffectConfig : ScriptableObject
{
    [Tooltip("Длительность действия эффекта (сек).")]
    [Min(0.1f)][SerializeField] private float _duration = 3f;

    [Tooltip("Интервал срабатывания тика эффекта (сек).")]
    [Min(0.1f)][SerializeField] private float _tickInterval = 1f;

    public float Duration => _duration;
    public float TickInterval => _tickInterval;
}
