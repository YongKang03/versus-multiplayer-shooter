using UnityEngine;

[CreateAssetMenu(menuName = "Game Data/State/Condition/Is Aiming With Current Gun")]
public class IsAimingWithCurrentGunCondition : ConditionSO
{
    public override bool Evaluate<T>(T context)
    {
        if (context is CombatStateManager manager)
        {
            return manager.IsAimingWithCurrentGun();
        }
        return false;
    }
}
