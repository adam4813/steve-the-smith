using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private List<OreScriptableObject> ores;
    private Dictionary<OreScriptableObject, int> oreCounts;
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
    }

    public void AddOre(OreScriptableObject oreScriptableObject, int i)
    {
        oreCounts[oreScriptableObject] += i;
    }
}