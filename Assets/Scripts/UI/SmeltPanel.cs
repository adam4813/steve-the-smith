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
        cancelButton.onClick.AddListener(() =>
        {
            UIManager.Instance.PlayClickSound();
            ShopUIManager.Instance.CloseSmelter();
        });
        smeltButton.onClick.AddListener(() =>
        {
            UIManager.Instance.PlayClickSound();
            OnSmelt();
        });
    }

    private void OnSmelt()
    {
        var selectedOre = oreSelectList.SelectedOreButton?.OreSo;
        if (selectedOre == null) return;

        var ingotSo = GameManager.Instance.IngotsList.Find(ingotSo =>
            ingotSo.ingredients.Exists(ingredient => ingredient.ore == selectedOre));

        if (ingotSo == null) return;

        if (!ingotSo.ingredients.TrueForAll(ingredient =>
                ingredient.amount <= GameManager.Instance.GetOreCount(ingredient.ore))) return;

        GameManager.Instance.AddIngot(ingotSo, 1);
        ingotSo.ingredients.ForEach(ingredient =>
        {
            GameManager.Instance.RemoveOre(ingredient.ore, ingredient.amount);
            UIManager.Instance.OreList.UpdateOreCount(ingredient.ore);
            UIManager.Instance.IngotList.UpdateIngotCount(ingotSo);
            oreSelectList.UpdateOreSelectButton(ingredient.ore);
        });

        GameManager.Instance.SaveState();
    }
}