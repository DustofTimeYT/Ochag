using Character;
using Reflex.Core;
using Reflex.Enums;
using UnityEngine;

public class SceneInstaller : MonoBehaviour, IInstaller
{
    public CharacterConfig characterConfig;
    public PlayerController playerController;
    public WeaponConfig startingWeaponConfig;

    public void InstallBindings(ContainerBuilder builder)
    {
        var sessionData = new CharacterSessionData(characterConfig);
        var characterGameLogic = new CharacterGameLogic();

        builder.RegisterValue(sessionData);
        builder.RegisterValue(characterGameLogic);
        builder.RegisterType(
            typeof(CharacterModel),
            new[]
            {
                typeof(IMoveControl), typeof(ITickable),
                typeof(IBattleModeControl), typeof(IDodgeControl),
                typeof(IStatsReadonly), typeof(IHealthControl), typeof(IStaminaControl)
            },
            Lifetime.Singleton,
            Reflex.Enums.Resolution.Lazy
        );

        var weaponSessionData = new WeaponSessionData();
        var weaponGameLogic = new WeaponGameLogic();
        var weaponModel = new WeaponModel(weaponSessionData, weaponGameLogic, startingWeaponConfig);

        builder.RegisterValue(weaponModel, new[] { typeof(IWeaponReadonly), typeof(IWeaponControl) });
        builder.RegisterValue(playerController);
    }
}
