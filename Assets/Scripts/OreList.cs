using System.Collections.Generic;
using UnityEngine;

public class OreList : MonoBehaviour
{
    [SerializeField] private OreCount oreCountPrefab;
    private readonly Dictionary<OreScriptableObject, OreCount> oreCounts = new();

    public void Init()
    {
        for (var i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }

        GameManager.Instance.OresList.ForEach(ore =>
        {
            var oreCount = Instantiate(oreCountPrefab, transform);
            oreCount.SetOreScriptableObject(ore);
            oreCount.UpdateOreCount(GameManager.Instance.GetOreCount(ore));
            oreCounts[ore] = oreCount;
        });
    }

    public void UpdateOreCount(OreScriptableObject oreScriptableObject, int oreCount)
    {
        oreCounts[oreScriptableObject].UpdateOreCount(oreCount);
    }
}