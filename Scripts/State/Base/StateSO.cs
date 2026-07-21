using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game Data/State SO")]
public class StateSO : ScriptableObject
{
    public List<StateBehaviourSO> enterStateBehaviours;
    public List<StateBehaviourSO> updateStateBehaviours;
    public List<StateBehaviourSO> exitStateBehaviours;
    public List<TransitionSO> transitions;

    public void EnterState<T, U>(T context, StateMachine<T, U> stateMachine)
    {
        foreach (var enter in enterStateBehaviours)
        {
            enter.EnterState(context, stateMachine);
        }
    }

    public void UpdateState<T, U>(T context, StateMachine<T, U> stateMachine)
    {
        foreach (var update in updateStateBehaviours)
        {
            update.UpdateState(context, stateMachine);
        }

        foreach (var t in transitions)
        {
            if (EvaluateTransition(t, context))
            {
                stateMachine.SwitchState(t.newState);
                return;
            }
        }
    }

    public void ExitState<T, U>(T context, StateMachine<T, U> stateMachine)
    {
        foreach (var exit in exitStateBehaviours)
        {
            exit.ExitState(context, stateMachine);
        }
    }

    private bool EvaluateTransition<T>(TransitionSO transition, T context)
    {
        if (transition.conditions == null || transition.conditions.Count == 0)
            return false;

        switch (transition.logicType)
        {
            case TransitionLogicType.And:
                foreach (var c in transition.conditions)
                {
                    if (!EvaluateCondition(c, context))
                        return false;
                }
                return true;

            case TransitionLogicType.Or:
                foreach (var c in transition.conditions)
                {
                    if (EvaluateCondition(c, context))
                        return true;
                }
                return false;
        }

        return false;
    }

    private bool EvaluateCondition<T>(ConditionGroupSO conditionGroup, T context)
    {
        return conditionGroup.condition.Evaluate(context) == conditionGroup.trueCondition;
    }
}
