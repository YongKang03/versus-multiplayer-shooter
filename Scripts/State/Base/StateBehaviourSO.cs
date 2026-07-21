using UnityEngine;

public class StateBehaviourSO : ScriptableObject
{
    public virtual void EnterState<T>(T context) { }
    public virtual void UpdateState<T>(T context) { }
    public virtual void ExitState<T>(T context) { }

    public virtual void EnterState<T, U>(T context, StateMachine<T, U> machine)
        => EnterState(context);

    public virtual void UpdateState<T, U>(T context, StateMachine<T, U> machine)
        => UpdateState(context);

    public virtual void ExitState<T, U>(T context, StateMachine<T, U> machine)
        => ExitState(context);
}