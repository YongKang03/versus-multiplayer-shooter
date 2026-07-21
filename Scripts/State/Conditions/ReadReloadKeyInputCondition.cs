using UnityEngine;

[CreateAssetMenu(menuName = "Game Data/State/Condition/Read Reload Key Input")]
public class ReadReloadKeyInputCondition : ConditionSO
{
    public override bool Evaluate<T>(T context)
    {
        if (context is CombatStateManager manager)
        {
            return manager.ReadReloadKeyInput();
        }
        return false;
    }
}
