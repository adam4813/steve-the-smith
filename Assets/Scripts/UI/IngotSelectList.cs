using System.Collections.Generic;
using UnityEngine;

public class IngotSelectList : MonoBehaviour
{
    [SerializeField] private IngotSelectButton ingotSelectButtonPrefab;
    private readonly Dictionary<IngotScriptableObject, IngotSelectButton> ingotSelectButtons = new();

    public IngotSelectButton SelectedIngotButton { get; private set; }

    private void OnEnable()
    {
        ClearIngotSelectButtons();
        GameManager.Instance.IngotsList.ForEach(ingotScriptableObject =>
        {
            var ingotSelectButton = Instantiate(ingotSelectButtonPrefab, transform);
            ingotSelectButton.SetIngotScriptableObject(ingotScriptableObject);
            ingotSelectButton.IngotButton.onClick.AddListener(() =>
            {
                UIManager.Instance.PlayClickSound();
                if (SelectedIngotButton != null)
                {
                    SelectedIngotButton.SetSelected(false);
                }

                SelectedIngotButton = ingotSelectButton;
                ingotSelectButton.SetSelected(true);
            });

            ingotSelectButtons[ingotScriptableObject] = ingotSelectButton;
        });
    }

    private void ClearIngotSelectButtons()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }

    private void OnDisable()
    {
        SelectedIngotButton = null;
        ClearIngotSelectButtons();
    }

    public void UpdateIngotSelectButton(IngotScriptableObject ingotScriptableObject)
    {
        ingotSelectButtons[ingotScriptableObject].UpdateIngotCount();
        if (SelectedIngotButton != ingotSelectButtons[ingotScriptableObject] ||
            GameManager.Instance.GetIngotCount(ingotScriptableObject) > 0) return;

        SelectedIngotButton.SetSelected(false);
        SelectedIngotButton = null;
    }

    public void UpdateIngotSelectButtons()
    {
        foreach (var ingotSelectButton in ingotSelectButtons.Values)
        {
            ingotSelectButton.UpdateIngotCount();
        }
    }
}