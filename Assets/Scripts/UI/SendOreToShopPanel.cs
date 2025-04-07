using UnityEngine;
using UnityEngine.UI;

public class SendOreToShopPanel : MonoBehaviour
{
    [SerializeField] private Button yesButton;
    [SerializeField] private Button cancelButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cancelButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });

        yesButton.onClick.AddListener(() =>
        {
            GameManager.Instance.SendOreToShop();
            gameObject.SetActive(false);
            UIManager.Instance.PortalButton.UseCharge();
        });
    }
}
