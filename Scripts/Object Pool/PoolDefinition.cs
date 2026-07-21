using UnityEngine;

[CreateAssetMenu(menuName = "Game Data/Pool")]
public class PoolDefinition : ScriptableObject
{
    public Component prefab;
    public Transform root;
}