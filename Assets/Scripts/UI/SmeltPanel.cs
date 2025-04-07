using UnityEngine;
using UnityEngine.UI;

public class SmeltPanel : MonoBehaviour
{
    [SerializeField] private Button smeltButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private OreSelectList oreSelectList;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        cancelButton.onClick.AddListener(() => ShopUIManager.Instance.CloseSmelter());
        smeltButton.onClick.AddListener(OnSmelt);
    }

    private void OnSmelt()
    {
        var selectedOre = oreSelectList.SelectedOreButton?.OreSo;
        if (selectedOre == null) return;

        GameManager.Instance.SmeltOre(selectedOre);
        ShopUIManager.Instance.OreList.UpdateOreCount(selectedOre);
        oreSelectList.UpdateOreSelectButton(selectedOre);
    }
}