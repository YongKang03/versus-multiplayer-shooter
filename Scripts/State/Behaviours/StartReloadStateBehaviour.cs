using UnityEngine;

[CreateAssetMenu(menuName = "Game Data/State/State Behaviour/Start Reload")]
public class StartReloadStateBehaviour : StateBehaviourSO
{
    public override void EnterState<T, U>(T context, StateMachine<T, U> stateMachine)
    {
        if (context is CombatStateManager manager)
        {
            manager.StartReload();
        }
    }
}
