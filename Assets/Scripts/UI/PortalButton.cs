using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PortalButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text portalCount;
    [SerializeField] private AudioSource portalSound;

    private void Start()
    {
        button.onClick.AddListener(() =>
        {
            if (GameManager.Instance.PortalCount <= 0)
            {
                return;
            }
            UIManager.Instance.PlayClickSound();
            UIManager.Instance.SendOreToShopPanel.gameObject.SetActive(true);
        });
    }

    public void SetPortalCount(int count)
    {
        portalCount.text = count.ToString();
    }

    public void UseCharge()
    {
        portalSound.Play();
        GameManager.Instance.UsePortalCount();
    }
}