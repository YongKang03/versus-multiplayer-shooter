using UnityEngine;

[CreateAssetMenu(menuName = "Game Data/State/Condition/Can Reload")]
public class CanReloadCondition : ConditionSO
{
    public override bool Evaluate<T>(T context)
    {
        if (context is CombatStateManager manager)
        {
            return manager.CanReload();
        }
        return false;
    }
}
