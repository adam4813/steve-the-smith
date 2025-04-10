using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IngotCost : MonoBehaviour
{
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image ingotImage;
    [SerializeField] private TMP_Text ingotCountText;

    public void SetIngotCost(IngotUpgradeCost ingotUpgradeCost)
    {
        ingotImage.sprite = ingotUpgradeCost.ingotSo.ingotSprite;
        ingotCountText.text = ingotUpgradeCost.count.ToString();

        var canAfford = GameManager.Instance.GetIngotCount(ingotUpgradeCost.ingotSo) >= ingotUpgradeCost.count;
        backgroundImage.color = canAfford ? Color.white : Color.red;
    }
}