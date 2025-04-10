using UnityEngine;
using UnityEngine.UI;

public class ShopPanel : MonoBehaviour
{
    [SerializeField] private Button sellButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private IngotSelectList ingotSelectList;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        cancelButton.onClick.AddListener(() =>
        {
            UIManager.Instance.PlayClickSound();
            ShopUIManager.Instance.CloseShop();
        });
        sellButton.onClick.AddListener(() =>
        {
            UIManager.Instance.PlayClickSound();
            OnSell();
        });
    }

    private void OnSell()
    {
        var ingotSo = ingotSelectList.SelectedIngotButton?.IngotSo;
        if (ingotSo == null || GameManager.Instance.GetIngotCount(ingotSo) == 0) return;

        GameManager.Instance.RemoveIngot(ingotSo, 1);
        UIManager.Instance.IngotList.UpdateIngotCount(ingotSo);
        ingotSelectList.UpdateIngotSelectButton(ingotSo);
        GameManager.Instance.AddMoney(ingotSo.ingotValue);
        GameManager.Instance.SaveState();
    }
}