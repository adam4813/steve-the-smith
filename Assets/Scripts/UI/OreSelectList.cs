using System.Collections.Generic;
using UnityEngine;

public class OreSelectList : MonoBehaviour
{
    [SerializeField] private OreSelectButton oreSelectButtonPrefab;
    private readonly Dictionary<OreScriptableObject, OreSelectButton> oreSelectButtons = new();

    public OreSelectButton SelectedOreButton { get; private set; }

    private void OnEnable()
    {
        ClearOreSelectButtons();
        GameManager.Instance.OresList.ForEach(oreScriptableObject =>
        {
            var oreSelectButton = Instantiate(oreSelectButtonPrefab, transform);
            oreSelectButton.SetOreScriptableObject(oreScriptableObject);
            oreSelectButton.OreButton.onClick.AddListener(() =>
            {
                UIManager.Instance.PlayClickSound();
                if (SelectedOreButton != null)
                {
                    SelectedOreButton.SetSelected(false);
                }

                SelectedOreButton = oreSelectButton;
                oreSelectButton.SetSelected(true);
            });

            oreSelectButtons[oreScriptableObject] = oreSelectButton;
        });
    }

    private void ClearOreSelectButtons()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }

    private void OnDisable()
    {
        SelectedOreButton = null;
        ClearOreSelectButtons();
    }

    public void UpdateOreSelectButton(OreScriptableObject oreScriptableObject)
    {
        oreSelectButtons[oreScriptableObject].UpdateOreCount();
        if (SelectedOreButton != oreSelectButtons[oreScriptableObject] ||
            GameManager.Instance.GetOreCount(oreScriptableObject) > 0) return;

        SelectedOreButton.SetSelected(false);
        SelectedOreButton = null;
    }

    public void UpdateOreSelectButtons()
    {
        foreach (var oreSelectButton in oreSelectButtons.Values)
        {
            oreSelectButton.UpdateOreCount();
        }
    }
}