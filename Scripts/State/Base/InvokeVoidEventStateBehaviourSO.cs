using UnityEngine;

[CreateAssetMenu(menuName = "Game Data/State/State Behaviour/Invoke Void Event")]
public class InvokeVoidEventBehaviourSO : StateBehaviourSO
{
    [SerializeField] VoidEventSO eventToInvoke;

    public override void EnterState<T, U>(T context, StateMachine<T, U> stateMachine)
    {
        eventToInvoke.InvokeEvent();
    }
}