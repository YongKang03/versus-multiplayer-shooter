using UnityEngine;

[CreateAssetMenu(menuName = "Game Data/State/Condition/Is Reload Completed")]
public class IsReloadCompletedCondition : ConditionSO
{
    public override bool Evaluate<T>(T context)
    {
        if (context is CombatStateManager manager)
        {
            return manager.IsReloadCompleted();
        }
        return false;
    }
}
