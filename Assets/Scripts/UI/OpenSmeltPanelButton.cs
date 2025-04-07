using UnityEngine;
using UnityEngine.UI;

public class OpenSmeltPanelButton : MonoBehaviour
{
    [SerializeField] private GameObject smeltPanel;
    [SerializeField] private Button button;

    private void Start()
    {
        button.onClick.AddListener(() => ShopUIManager.Instance.OpenSmelter());
    }
}