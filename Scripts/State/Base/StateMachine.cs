using System.Collections.Generic;

public class StateMachine<TContext, TStateType>
{
    private TContext context;
    private Dictionary<TStateType, StateSO> stateTypeDict;
    private Dictionary<StateSO, TStateType> stateDict;
    private TStateType currentStateType;
    private StateSO currentState;

    public StateMachine(TContext context)
    {
        this.context = context;
        stateTypeDict = new Dictionary<TStateType, StateSO>();
        stateDict = new Dictionary<StateSO, TStateType>();
    }

    public void RegisterState(TStateType stateType, StateSO state)
    {
        stateTypeDict[stateType] = state;
        stateDict[state] = stateType;
    }

    public void InitializeState(TStateType initialStateType)
    {
        currentStateType = initialStateType;
        currentState = stateTypeDict[currentStateType];
        currentState.EnterState(context, this);
    }

    public void UpdateState()
    {
        currentState.UpdateState(context, this);
    }

    public TStateType GetCurrentStateType()
    {
        return currentStateType;
    }

    public void SwitchState(StateSO newState)
    {
        if (newState == currentState)
            return;

        currentState.ExitState(context, this);
        currentState = newState;
        currentStateType = stateDict[newState];
        currentState.EnterState(context, this);
    }
}