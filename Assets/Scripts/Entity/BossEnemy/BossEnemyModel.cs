using UnityEngine;
using BossEnemy;
using Game.Entity;

/// <summary>
/// Фасад для связи логики и данных сессии босса с остальной системой.
/// Наследует <see cref="EntityModel{TSessionData, TGameLogic}"/>.
/// Реализует <see cref="IBossEnemyControl"/>.
/// </summary>
public class BossEnemyModel : EntityModel<BossEnemySessionData, BossEnemyGameLogic>, IBossEnemyControl
{
    public BossEnemyModel(BossEnemySessionData sessionData, BossEnemyGameLogic gameLogic) : base(sessionData, gameLogic)
    {
    }
}
