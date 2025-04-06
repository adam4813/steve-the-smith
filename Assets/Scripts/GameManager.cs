using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private OreList oreList;
    [SerializeField] private DurabilityMeter durabilityMeter;
    [SerializeField] private List<OreScriptableObject> ores;
    [SerializeField] private int initialDurability = 100;
    private Dictionary<OreScriptableObject, int> oreCounts;

    private int maxDurability;
    private int durability;

    public List<OreScriptableObject> OresList => ores;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        oreCounts = new Dictionary<OreScriptableObject, int>();
        foreach (var ore in ores)
        {
            oreCounts[ore] = 0;
        }
        oreList.Init();
        SetDurability(initialDurability);
        SetMaxDurability(initialDurability);
    }

    public void AddOre(OreScriptableObject oreScriptableObject, int i)
    {
        oreCounts[oreScriptableObject] += i;

        oreList.UpdateOreCount(oreScriptableObject, oreCounts[oreScriptableObject]);
    }

    public int GetOreCount(OreScriptableObject ore)
    {
        return oreCounts[ore];
    }

    public void SetMaxDurability(int newMaxDurability)
    {
        maxDurability = newMaxDurability;
        durabilityMeter.SetMaxDurability(newMaxDurability);
    }

    public void SetDurability(int newDurability)
    {
        durability = newDurability;
        durabilityMeter.SetDurability(newDurability);
    }

    public int GetDurability()
    {
        return durability;
    }
}