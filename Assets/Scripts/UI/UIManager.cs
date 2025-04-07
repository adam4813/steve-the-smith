using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private DurabilityMeter durabilityMeter;
    [SerializeField] private OreList oreList;
    [SerializeField] private IngotList ingotList;
    [SerializeField] private MoneyCount moneyCount;
    [SerializeField] private DeathPanel deathPanel;
    [SerializeField] private GameObject durabilityWarning;

    public DurabilityMeter DurabilityMeter => durabilityMeter;
    public OreList OreList => oreList;
    public IngotList IngotList => ingotList;
    public MoneyCount MoneyCount => moneyCount;
    public DeathPanel DeathPanel => deathPanel;
    public GameObject DurabilityWarning => durabilityWarning;

    public static UIManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
