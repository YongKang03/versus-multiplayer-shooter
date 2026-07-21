using System.Collections.Generic;
using UnityEngine;

public class CombatStateManager : MonoBehaviour
{
    [SerializeField] private List<CombatStateDictionary> states;
    [SerializeField] private PlayerCombat playerCombat;
    [SerializeField] private PlayerCameraController playerCameraController;
    
    private StateMachine<CombatStateManager, CombatStateType> stateMachine;

    private void Start()
    {
        stateMachine = new StateMachine<CombatStateManager, CombatStateType>(this);
        foreach (CombatStateDictionary entry in states)
        {
            stateMachine.RegisterState(entry.stateType, entry.state);
        }
        stateMachine.InitializeState(CombatStateType.Idle);
    }

    private void Update()
    {
        if (playerCombat == null || !playerCombat.IsOwner) return;
        //if (Time.frameCount % 60 == 0)
        //{
        //    Debug.Log("Current Combat State: " + stateMachine.GetCurrentStateType());
        //}
        stateMachine.UpdateState();
    }

    public CombatStateType GetCurrentStateType()
    {
        return stateMachine.GetCurrentStateType();
    }

    public bool ReadAimKeyInput()
    {
        return playerCombat != null && playerCombat.ReadAimKeyInput();
    }

    public bool ReadReloadKeyInput()
    {
        return playerCombat != null && playerCombat.ReadReloadKeyInput();
    }

    public void EnterAim()
    {
        if (playerCombat != null) playerCombat.EnterAim(); playerCameraController.EnterAim();
    }

    public void ExitAim()
    {
        if (playerCombat != null) playerCombat.ExitAim(); playerCameraController.ExitAim();
    }

    public bool CanReload()
    {
        return playerCombat != null && playerCombat.CanReload();
    }

    public void StartReload()
    {
        if (playerCombat != null) playerCombat.StartReload();
    }

    public bool IsReloadCompleted()
    {
        return playerCombat == null || playerCombat.IsReloadCompleted();
    }

    public bool CanCancelReload()
    {
        return playerCombat != null && playerCombat.CanCancelReload();
    }

    public void ExitReload()
    {
        if (playerCombat != null) playerCombat.ExitReload();
    }

    public bool GetCurrentGun()
    {
        return playerCombat != null && playerCombat.GetCurrentGun();
    }

    public bool IsReloadingCurrentGun()
    {
        return playerCombat != null && playerCombat.IsReloadingCurrentGun();
    }

    public bool IsAimingWithCurrentGun()
    {
        return playerCombat != null && playerCombat.IsAimingWithCurrentGun();
    }
}