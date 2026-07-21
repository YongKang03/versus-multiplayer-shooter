using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Game Data/Event/Void Event")]
public class VoidEventSO : ScriptableObject
{
    public event Action OnEventRaised;

    public void InvokeEvent()
    {
        OnEventRaised?.Invoke();
    }
}
