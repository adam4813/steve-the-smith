using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private List<OreScriptableObject> ores;
    [SerializeField] private List<IngotScriptableObject> ingots;
    [SerializeField] private List<PickaxeUpgradeScriptableObject> pickaxeUpgrades;
    [SerializeField] private int initialDurability = 100;
    [SerializeField] private int initialMoney = 100;
    [SerializeField] private PickaxeUpgradeScriptableObject startingPickaxe;

    private Dictionary<int, PickaxeUpgradeScriptableObject> pickaxeLevels;
    private Dictionary<IngotScriptableObject, int> ingotCounts;
    private int durability;
    private int portalCountValue;
    private int usedPortalCount;

    public List<OreScriptableObject> OresList => ores;
    public List<IngotScriptableObject> IngotsList => ingots;
    public int Money { get; private set; }
    public int MaxDurability => CurrentPickaxe.maxDurability;
    public PickaxeUpgradeScriptableObject CurrentPickaxe { get; private set; }
    public Dictionary<OreScriptableObject, int> OreCount { get; private set; }
    public Dictionary<OreScriptableObject, int> MineOreCount { get; private set; }
    public int PortalCount => portalCountValue - usedPortalCount;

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
        CurrentPickaxe = startingPickaxe;
        durability = CurrentPickaxe.maxDurability;
        Money = initialMoney;
        OreCount = new Dictionary<OreScriptableObject, int>();
        foreach (var ore in ores)
        {
            OreCount[ore] = 0;
        }

        MineOreCount = new Dictionary<OreScriptableObject, int>();
        foreach (var ore in ores)
        {
            MineOreCount[ore] = 0;
        }

        ingotCounts = new Dictionary<IngotScriptableObject, int>();
        foreach (var ingot in ingots)
        {
            ingotCounts[ingot] = 0;
        }

        pickaxeLevels = new Dictionary<int, PickaxeUpgradeScriptableObject>();
        foreach (var upgrade in pickaxeUpgrades)
        {
            pickaxeLevels[upgrade.upgradeLevel] = upgrade;
        }

        LoadState();

        if (UIManager.Instance != null)
        {
            InitGameUI();
            InitMine();
        }
    }

    public void LoadState()
    {
        CurrentPickaxe = pickaxeLevels[PlayerPrefs.GetInt("pickaxe level", 0)];
        durability = PlayerPrefs.GetInt("durability", CurrentPickaxe.maxDurability);
        Money = PlayerPrefs.GetInt("money", initialMoney);
        foreach (var ore in ores)
        {
            OreCount[ore] = PlayerPrefs.GetInt(ore.name, 0);
        }

        foreach (var ingot in ingots)
        {
            ingotCounts[ingot] = PlayerPrefs.GetInt(ingot.name, 0);
        }
    }

    public void SaveState()
    {
        PlayerPrefs.SetInt("durability", durability);
        PlayerPrefs.SetInt("pickaxe level", CurrentPickaxe.upgradeLevel);
        PlayerPrefs.SetInt("money", Money);
        foreach (var ore in ores)
        {
            PlayerPrefs.SetInt(ore.name, OreCount[ore]);
        }

        foreach (var ingot in ingots)
        {
            PlayerPrefs.SetInt(ingot.name, ingotCounts[ingot]);
        }
    }

    public void AddOre(OreScriptableObject oreScriptableObject, int i)
    {
        MineOreCount[oreScriptableObject] += i;

        UIManager.Instance.OreList.UpdateOreCount(oreScriptableObject);
    }

    public void RemoveOre(OreScriptableObject oreScriptableObject, int i)
    {
        OreCount[oreScriptableObject] -= i;
        UIManager.Instance.OreList.UpdateOreCount(oreScriptableObject);
    }

    public int GetOreCount(OreScriptableObject ore)
    {
        return OreCount[ore];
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

    public void SetDurability(int newDurability)
    {
        durability = newDurability;
        UIManager.Instance.DurabilityMeter.SetDurability(newDurability);
        if (durability <= 0)
        {
            UIManager.Instance.DeathPanel.gameObject.SetActive(true);
        }
        else if ((float)durability / MaxDurability < 0.10f)
        {
            UIManager.Instance.DurabilityWarning.SetActive(true);
        }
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
            UIManager.Instance.DurabilityMeter.SetMaxDurability(MaxDurability);
            SetDurability(durability);
        }

        if (UIManager.Instance.MoneyCount)
        {
            UIManager.Instance.MoneyCount.SetMoney(Money);
        }

        if (UIManager.Instance.DeathPanel)
        {
            UIManager.Instance.DeathPanel.gameObject.SetActive(false);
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

    public void SendOreToShop()
    {
        foreach (var ore in ores)
        {
            OreCount[ore] += MineOreCount[ore];
        }

        ClearMineOre();

        UIManager.Instance.OreList.UpdateOreCounts();
        UIManager.Instance.SendOreToShopPanel.gameObject.SetActive(false);
    }

    public void ClearMineOre()
    {
        foreach (var ore in ores)
        {
            MineOreCount[ore] = 0;
        }
    }

    public PickaxeUpgradeScriptableObject GetNextPickaxeUpgrade()
    {
        return pickaxeLevels[CurrentPickaxe.upgradeLevel + 1];
    }

    public void UpgradePickaxe(PickaxeUpgradeScriptableObject nextUpgrade)
    {
        CurrentPickaxe = nextUpgrade;
        RemoveMoney(nextUpgrade.upgradeCost);
        durability = nextUpgrade.maxDurability;
        nextUpgrade.ingotUpgradeCosts.ForEach(ingotUpgradeCost =>
        {
            RemoveIngot(ingotUpgradeCost.ingotSo, ingotUpgradeCost.count);
        });
        UIManager.Instance.IngotList.UpdateIngotCounts();
    }

    public void SetPortalCount(int count)
    {
        portalCountValue = count;
        UIManager.Instance.PortalButton.SetPortalCount(PortalCount);
    }

    public void UsePortalCount()
    {
        if (usedPortalCount >= portalCountValue) return;

        usedPortalCount++;
        UIManager.Instance.PortalButton.SetPortalCount(PortalCount);
    }
}