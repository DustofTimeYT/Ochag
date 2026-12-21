using UnityEngine;
using Game.Entity;

/// <summary>
/// Контроллер босса. Отвечает за действия игрового объекта.
/// Наследует <see cref="EntityController"/>.
/// </summary>
public class BossEnemyController : EntityController
{
    protected override Vector3 GetMoveDirection()
    {
        throw new System.NotImplementedException();
    }
}
