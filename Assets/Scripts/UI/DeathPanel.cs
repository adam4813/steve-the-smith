using UnityEngine;
using UnityEngine.UI;

public class DeathPanel : MonoBehaviour
{
    [SerializeField] private Button portalButton;
    [SerializeField] private Button leaveMineButton;

    private void Start()
    {
        portalButton.onClick.AddListener(() =>
        {
            UIManager.Instance.PlayClickSound();
            GameManager.Instance.SendOreToShop();
            UIManager.Instance.PortalButton.UseCharge();
            portalButton.gameObject.SetActive(false);
        });

        leaveMineButton.onClick.AddListener(() =>
        {
            UIManager.Instance.PlayClickSound();
            SceneSwitcher.Instance.GoToShop();
        });
    }

    private void OnEnable()
    {
        portalButton.gameObject.SetActive(GameManager.Instance.PortalCount > 0);
    }
}
