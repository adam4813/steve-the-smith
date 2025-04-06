using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DurabilityMeter : MonoBehaviour
{
    [SerializeField] private Slider durabilitySlider;
    [SerializeField] private TMP_Text durabilityText;

    public void SetMaxDurability(int maxDurability)
    {
        var difference = maxDurability - (int)durabilitySlider.maxValue;
        durabilitySlider.maxValue = maxDurability;
        durabilitySlider.value += difference;
    }

    public void SetDurability(int durability)
    {
        durabilitySlider.value = durability;
        durabilityText.text = durability.ToString();
    }
}
