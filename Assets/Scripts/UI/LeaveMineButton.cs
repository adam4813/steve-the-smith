using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class LeaveMineButton : MonoBehaviour
{
    [SerializeField] private Button leaveMineButton;
    [SerializeField] private GameObject leaveMinePanel;

    private void Start()
    {
        leaveMineButton.onClick.AddListener(() =>
        {
            if (GameManager.Instance.MineOreCount.Any(mineOre => mineOre.Value > 0))
            {
                leaveMinePanel.SetActive(true);
                return;
            }
            UIManager.Instance.PlayClickSound();
            SceneSwitcher.Instance.GoToShop();
        });
    }
}
