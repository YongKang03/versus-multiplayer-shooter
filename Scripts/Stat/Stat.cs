using System;
using UnityEngine;

public enum StatType
{
    Health
}

[System.Serializable]
public class Stat
{
    public StatType statType;
    public StatData statData;
    private float currentValue;
    private float maxValue;

    public event Action OnStatValueChanged;

    public void Init(float baseValue, float maxValue)
    {
        currentValue = baseValue;
        this.maxValue = maxValue;
    }

    public float GetCurrentValue()
    {
        return currentValue;
    }

    public float GetMaxValue()
    {
        return maxValue;
    }

    public virtual void Modify(float amount)
    {
        currentValue = Mathf.Clamp(currentValue + amount, 0, maxValue);
        OnStatValueChanged?.Invoke();
    }

    public virtual void Configure(float newCurrentValue, float newMaxValue)
    {
        Init(newCurrentValue, newMaxValue);
        OnStatValueChanged?.Invoke();
    }

    // 内部方法：直接设置当前值（用于网络同步，不触发 Modify 的 Clamp）
    public void SetCurrentValueDirectly(float value)
    {
        currentValue = Mathf.Clamp(value, 0, maxValue);
        OnStatValueChanged?.Invoke();
    }
}