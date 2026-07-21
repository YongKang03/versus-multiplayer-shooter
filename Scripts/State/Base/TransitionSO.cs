using System.Collections.Generic;

public enum TransitionLogicType
{
    And,
    Or
}

[System.Serializable]
public class TransitionSO
{
    public List<ConditionGroupSO> conditions;
    public TransitionLogicType logicType;
    public StateSO newState;
}