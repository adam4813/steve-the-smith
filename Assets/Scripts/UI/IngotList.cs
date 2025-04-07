using System.Collections.Generic;
using UnityEngine;

public class IngotList : MonoBehaviour
{
    [SerializeField] private IngotCount ingotCountPrefab;
    private readonly Dictionary<IngotScriptableObject, IngotCount> ingotCounts = new();

    public void Init()
    {
        for (var i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }

        GameManager.Instance.IngotsList.ForEach(ingot =>
        {
            var ingotCount = Instantiate(ingotCountPrefab, transform);
            ingotCount.SetIngotScriptableObject(ingot);
            ingotCount.UpdateOreCount();
            ingotCounts[ingot] = ingotCount;
        });
    }

    public void UpdateIngotCount(IngotScriptableObject oreScriptableObject)
    {
        ingotCounts[oreScriptableObject].UpdateOreCount();
    }

    public void UpdateIngotCounts()
    {
        foreach (var oreSelectButton in ingotCounts.Values)
        {
            oreSelectButton.UpdateOreCount();
        }
    }
}