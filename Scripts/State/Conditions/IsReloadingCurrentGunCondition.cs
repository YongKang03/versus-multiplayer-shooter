using UnityEngine;

[CreateAssetMenu(menuName = "Game Data/State/Condition/Is Reloading Current Gun")]
public class IsReloadingCurrentGunCondition : ConditionSO
{
    public override bool Evaluate<T>(T context)
    {
        if (context is CombatStateManager manager)
        {
            return manager.IsReloadingCurrentGun();
        }
        return false;
    }
}
