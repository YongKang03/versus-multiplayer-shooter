using UnityEngine;

[CreateAssetMenu(menuName = "Game Data/State/State Behaviour/Exit Reload")]
public class ExitReloadStateBehaviour : StateBehaviourSO
{
    public override void ExitState<T, U>(T context, StateMachine<T, U> stateMachine)
    {
        if (context is CombatStateManager manager)
        {
            manager.ExitReload();
        }
    }
}
