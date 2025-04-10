using System.Collections.Generic;
using UnityEngine;

public class IngotCostList : MonoBehaviour
{
    [SerializeField] private IngotCost ingotCostPrefab;

    public void SetIngotCosts(List<IngotUpgradeCost> ingotUpgradeCosts)
    {
        ClearIngotSelectButtons();
        ingotUpgradeCosts.ForEach(ingotUpgradeCost =>
        {
            var ingotSelectButton = Instantiate(ingotCostPrefab, transform);
            ingotSelectButton.SetIngotCost(ingotUpgradeCost);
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
        ClearIngotSelectButtons();
    }
}