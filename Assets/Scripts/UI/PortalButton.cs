using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PortalButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text portalCount;

    private int portalCountValue;
    private int usedPortalCount;

    private void Start()
    {
        button.onClick.AddListener(() =>
        {
            if (usedPortalCount >= portalCountValue)
            {
                return;
            }
            UIManager.Instance.SendOreToShopPanel.gameObject.SetActive(true);
        });
    }

    public void SetPortalCount(int count)
    {
        portalCountValue = count;
        portalCount.text = (portalCountValue - usedPortalCount).ToString();
    }

    public void UseCharge()
    {
        usedPortalCount++;
    }
}