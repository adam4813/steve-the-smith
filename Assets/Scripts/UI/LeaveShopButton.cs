using UnityEngine;
using UnityEngine.UI;

public class LeaveShopButton : MonoBehaviour
{
    [SerializeField] private Button leaveShopButton;

    private void Start()
    {
        leaveShopButton.onClick.AddListener(() =>
        {
            UIManager.Instance.PlayClickSound();
            SceneSwitcher.Instance.GoToMine();
        });
    }
}
