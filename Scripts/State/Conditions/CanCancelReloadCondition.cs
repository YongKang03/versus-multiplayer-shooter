using UnityEngine;

[CreateAssetMenu(menuName = "Game Data/State/Condition/Can Cancel Reload")]
public class CanCancelReloadCondition : ConditionSO
{
    public override bool Evaluate<T>(T context)
    {
        if (context is CombatStateManager manager)
        {
            return manager.CanCancelReload();
        }
        return false;
    }
}
