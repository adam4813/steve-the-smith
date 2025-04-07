using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PortalButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text portalCount;
    [SerializeField] private AudioSource portalSound;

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
            UIManager.Instance.PlayClickSound();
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
        portalSound.Play();
        usedPortalCount++;
    }
}