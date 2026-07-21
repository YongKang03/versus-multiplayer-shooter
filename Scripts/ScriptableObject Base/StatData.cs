using UnityEngine;

[CreateAssetMenu(fileName = "NewStatData", menuName = "Game Data/Stat Data")]
public class StatData : ScriptableObject
{
    public float baseValue;
    public float maxValue;
}