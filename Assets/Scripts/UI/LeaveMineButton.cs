using UnityEngine;
using UnityEngine.UI;

public class LeaveMineButton : MonoBehaviour
{
    [SerializeField] private Button leaveMineButton;

    private void Start()
    {
        leaveMineButton.onClick.AddListener(SceneSwitcher.Instance.GoToShop);
    }
}
