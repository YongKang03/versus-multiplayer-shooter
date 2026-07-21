using UnityEngine;
using UnityEngine.UI;

public class DisplayBar : MonoBehaviour
{
    public Image fillImage;
    public StatManager statManager;
    public StatType statType;
    Stat stat;

    void Start()
    {
        if ((stat = statManager.GetStat(statType)) != null)
        {
            stat.OnStatValueChanged += UpdateBar;
        }
        UpdateBar();
    }

    void UpdateBar()
    {
        if (fillImage != null && stat != null)
            fillImage.fillAmount = stat.GetMaxValue() <= 0 ? 0f : stat.GetCurrentValue() / stat.GetMaxValue();
    }

    private void OnDisable()
    {
        if (stat != null)
            stat.OnStatValueChanged -= UpdateBar;
    }
}