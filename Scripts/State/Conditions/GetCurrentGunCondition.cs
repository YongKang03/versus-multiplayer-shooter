using UnityEngine;

[CreateAssetMenu(menuName = "Game Data/State/Condition/Get Current Gun")]
public class GetCurrentGunCondition : ConditionSO
{
    public override bool Evaluate<T>(T context)
    {
        if (context is CombatStateManager manager)
        {
            return manager.GetCurrentGun();
        }
        return false;
    }
}
