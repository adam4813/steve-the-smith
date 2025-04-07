using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private List<OreScriptableObject> ores;
    [SerializeField] private int initialDurability = 100;
    [SerializeField] private PerlinNoiseMap perlinNoiseMap;

    private Dictionary<OreScriptableObject, int> oreCounts;
    private PlayerMovement player;
    private Vector3 spawnPoint;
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

    public int GetOreCount(OreScriptableObject ore)
    {
        return oreCounts[ore];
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

    public void LeaveMine()
    {
        player.transform.position = spawnPoint;
    }

    public void InitGameUI()
    {
        if (UIManager.Instance.OreList)
        {
            UIManager.Instance.OreList.Init();
        }

        if (UIManager.Instance.DurabilityMeter)
        {
            SetMaxDurability(initialDurability);
            SetDurability(initialDurability);
        }
    }

    public void InitMine()
    {
        player = FindFirstObjectByType<PlayerMovement>();
        if (!player) return;

        player.gameObject.SetActive(false);
        spawnPoint = player.transform.position;
        //perlinNoiseMap.Init();
        player.gameObject.SetActive(true);
    }

    public void SmeltOre(OreScriptableObject selectedOre)
    {
        Debug.Log($"Smelting {selectedOre.name}");
        oreCounts[selectedOre] -= 1;
    }
}