using UnityEngine;

[CreateAssetMenu(menuName = "Game Data/State/State Behaviour/Enter Aim")]
public class EnterAimStateBehaviour : StateBehaviourSO
{
    public override void EnterState<T, U>(T context, StateMachine<T, U> stateMachine)
    {
        if (context is CombatStateManager manager)
        {
            manager.EnterAim();
        }
    }
}
