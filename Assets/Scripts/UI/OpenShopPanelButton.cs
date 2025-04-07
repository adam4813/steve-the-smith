using UnityEngine;
using UnityEngine.UI;

public class OpenShopPanelButton : MonoBehaviour
{
    [SerializeField] private Button button;

    private void Start()
    {
        button.onClick.AddListener(() => ShopUIManager.Instance.OpenShop());
    }
}