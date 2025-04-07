using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private DurabilityMeter durabilityMeter;
    [SerializeField] private OreList oreList;
    [SerializeField] private IngotList ingotList;
    [SerializeField] private MoneyCount moneyCount;
    [SerializeField] private DeathPanel deathPanel;
    [SerializeField] private GameObject durabilityWarning;
    [SerializeField] private PortalButton portalButton;
    [SerializeField] private SendOreToShopPanel sendOreToShopPanel;
    [SerializeField] private AudioSource clickSound;

    public DurabilityMeter DurabilityMeter => durabilityMeter;
    public OreList OreList => oreList;
    public IngotList IngotList => ingotList;
    public MoneyCount MoneyCount => moneyCount;
    public DeathPanel DeathPanel => deathPanel;
    public GameObject DurabilityWarning => durabilityWarning;
    public PortalButton PortalButton => portalButton;
    public SendOreToShopPanel SendOreToShopPanel => sendOreToShopPanel;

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
    public void PlayClickSound()
    {
        clickSound.Play();
    }
}
