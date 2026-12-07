using UnityEngine;
using Game.Entity;

/// <summary>
/// Контроллер обычного врага. Отвечает за действия игрового объекта.
/// Наследует <see cref="EntityController"/>.
/// </summary>
public class CommonEnemyController : EntityController
{
    protected override Vector3 GetMoveDirection()
    {
        throw new System.NotImplementedException();
    }
}
