using UnityEngine;
using UnityEngine.UI;

public class OpenUpgradePanelButton : MonoBehaviour
{
    [SerializeField] private Button button;

    private void Start()
    {
        button.onClick.AddListener(() =>
        {
            UIManager.Instance.PlayClickSound();
            ShopUIManager.Instance.OpenUpgradePanel();
        });
    }
}
