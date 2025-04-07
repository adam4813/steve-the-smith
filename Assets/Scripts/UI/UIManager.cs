using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private DurabilityMeter durabilityMeter;
    [SerializeField] private OreList oreList;
    [SerializeField] private IngotList ingotList;

    public DurabilityMeter DurabilityMeter => durabilityMeter;
    public OreList OreList => oreList;
    public IngotList IngotList => ingotList;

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
