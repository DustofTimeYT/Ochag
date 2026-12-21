using UnityEngine;
using CommonEnemy;
using Game.Entity;

/// <summary>
/// Фасад для связи логики и данных сессии обычного врага с остальной системой.
/// Наследует <see cref="EntityModel{TSessionData, TGameLogic}"/>.
/// Реализует <see cref="ICommonEnemyControl"/>.
/// </summary>
public class CommonEnemyModel : EntityModel<CommonEnemySessionData, CommonEnemyGameLogic>, ICommonEnemyControl
{
    public CommonEnemyModel(CommonEnemySessionData sessionData, CommonEnemyGameLogic gameLogic) : base(sessionData, gameLogic)
    {
    }
}
