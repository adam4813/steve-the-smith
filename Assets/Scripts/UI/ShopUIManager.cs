using UnityEngine;

public class ShopUIManager : MonoBehaviour
{
    public static ShopUIManager Instance { get; private set; }

    [SerializeField] private GameObject panels;
    [SerializeField] private SmeltPanel smeltPanel;
    [SerializeField] private OreList oreList;

    public OreList OreList => oreList;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            panels.SetActive(false);
            smeltPanel.gameObject.SetActive(false);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OpenSmelter()
    {
        panels.SetActive(true);
        smeltPanel.gameObject.SetActive(true);
    }

    public void CloseSmelter()
    {
        panels.SetActive(false);
        smeltPanel.gameObject.SetActive(false);
    }
}