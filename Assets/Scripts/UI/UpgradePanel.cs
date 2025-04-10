using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradePanel : MonoBehaviour
{
    [SerializeField] private TMP_Text upgradeText;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private TMP_Text upgradeNameText;
    [SerializeField] private IngotCostList ingotSelectList;

    private void Start()
    {
        cancelButton.onClick.AddListener(() =>
        {
            UIManager.Instance.PlayClickSound();
            ShopUIManager.Instance.CloseUpgradePanel();
        });
        upgradeButton.onClick.AddListener(() =>
        {
            var nextUpgrade = GameManager.Instance.GetNextPickaxeUpgrade();
            UIManager.Instance.PlayClickSound();
            GameManager.Instance.UpgradePickaxe(nextUpgrade);
            ShopUIManager.Instance.CloseUpgradePanel();
            GameManager.Instance.SaveState();
        });
    }

    private void OnEnable()
    {
        var nextUpgrade = GameManager.Instance.GetNextPickaxeUpgrade();

        if (nextUpgrade == null)
        {
            upgradeButton.interactable = false;
            upgradeNameText.text = "No upgrade available";
            ingotSelectList.gameObject.SetActive(false);
            upgradeText.text = "";
            return;
        }

        upgradeText.text = nextUpgrade.upgradeCost.ToString();
        upgradeNameText.text = nextUpgrade.upgradeName;
        upgradeButton.interactable = GameManager.Instance.Money >= nextUpgrade.upgradeCost;

        ingotSelectList.gameObject.SetActive(nextUpgrade.ingotUpgradeCosts.Count > 0);
        if (nextUpgrade.ingotUpgradeCosts.Count > 0)
        {
            ingotSelectList.SetIngotCosts(nextUpgrade.ingotUpgradeCosts);
        }
    }
}