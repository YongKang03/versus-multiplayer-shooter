using UnityEngine;

[CreateAssetMenu(menuName = "Game Data/State/Condition/Read Aim Key Input")]
public class ReadAimKeyInputCondition : ConditionSO
{
    public override bool Evaluate<T>(T context)
    {
        if (context is CombatStateManager manager)
        {
            return manager.ReadAimKeyInput();
        }
        return false;
    }
}
