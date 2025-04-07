using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private List<OreScriptableObject> ores;
    [SerializeField] private List<IngotScriptableObject> ingots;
    [SerializeField] private int initialDurability = 100;
    [SerializeField] private int initialMoney = 100;

    private Dictionary<OreScriptableObject, int> oreCounts;
    private Dictionary<IngotScriptableObject, int> ingotCounts;
    private int maxDurability;
    private int durability;

    public List<OreScriptableObject> OresList => ores;
    public List<IngotScriptableObject> IngotsList => ingots;
    public int Money { get; private set; }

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
        durability = initialDurability;
        maxDurability = initialDurability;
        Money = initialMoney;
        oreCounts = new Dictionary<OreScriptableObject, int>();
        foreach (var ore in ores)
        {
            oreCounts[ore] = 0;
        }

        ingotCounts = new Dictionary<IngotScriptableObject, int>();
        foreach (var ingot in ingots)
        {
            ingotCounts[ingot] = 0;
        }

        if (UIManager.Instance != null)
        {
            InitGameUI();
            InitMine();
        }
    }

    public void AddOre(OreScriptableObject oreScriptableObject, int i)
    {
        oreCounts[oreScriptableObject] += i;

        UIManager.Instance.OreList.UpdateOreCount(oreScriptableObject);
    }

    public void RemoveOre(OreScriptableObject oreScriptableObject, int i)
    {
        oreCounts[oreScriptableObject] -= i;
        UIManager.Instance.OreList.UpdateOreCount(oreScriptableObject);
    }

    public int GetOreCount(OreScriptableObject ore)
    {
        return oreCounts[ore];
    }

    public void AddIngot(IngotScriptableObject ingotScriptableObject, int i)
    {
        ingotCounts[ingotScriptableObject] += i;
    }

    public int GetIngotCount(IngotScriptableObject ingot)
    {
        return ingotCounts[ingot];
    }

    public void RemoveIngot(IngotScriptableObject ingotScriptableObject, int i)
    {
        ingotCounts[ingotScriptableObject] -= i;
    }

    public void AddMoney(int amount)
    {
        Money += amount;
        UIManager.Instance.MoneyCount.SetMoney(Money);
    }

    public void RemoveMoney(int amount)
    {
        Money -= amount;
        UIManager.Instance.MoneyCount.SetMoney(Money);
    }

    public void SetMaxDurability(int newMaxDurability)
    {
        maxDurability = newMaxDurability;
        UIManager.Instance.DurabilityMeter.SetMaxDurability(newMaxDurability);
    }

    public void SetDurability(int newDurability)
    {
        durability = newDurability;
        UIManager.Instance.DurabilityMeter.SetDurability(newDurability);
    }

    public int GetDurability()
    {
        return durability;
    }

    public void InitGameUI()
    {
        if (UIManager.Instance.OreList)
        {
            UIManager.Instance.OreList.Init();
        }

        if (UIManager.Instance.IngotList)
        {
            UIManager.Instance.IngotList.Init();
        }

        if (UIManager.Instance.DurabilityMeter)
        {
            SetMaxDurability(maxDurability);
            SetDurability(durability);
        }

        if (UIManager.Instance.MoneyCount)
        {
            UIManager.Instance.MoneyCount.SetMoney(Money);
        }
    }

    public void InitMine()
    {
        var player = FindFirstObjectByType<PlayerMovement>();
        if (!player) return;

        player.gameObject.SetActive(false);
        PerlinNoiseMap.Instance.Init();
        player.gameObject.SetActive(true);
    }
}