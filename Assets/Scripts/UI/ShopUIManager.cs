using System;
using UnityEngine;

public class ShopUIManager : MonoBehaviour
{
    public static ShopUIManager Instance { get; private set; }

    [SerializeField] private GameObject panels;
    [SerializeField] private SmeltPanel smeltPanel;
    [SerializeField] private ShopPanel shopPanel;
    [SerializeField] private UpgradePanel upgradePanel;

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

    private void Start()
    {
        panels.SetActive(false);
        smeltPanel.gameObject.SetActive(false);
        shopPanel.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        smeltPanel.gameObject.SetActive(false);
        shopPanel.gameObject.SetActive(false);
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

    public void OpenShop()
    {
        panels.SetActive(true);
        shopPanel.gameObject.SetActive(true);
    }

    public void CloseShop()
    {
        panels.SetActive(false);
        shopPanel.gameObject.SetActive(false);
    }

    public void OpenUpgradePanel()
    {
        panels.SetActive(true);
        upgradePanel.gameObject.SetActive(true);
    }

    public void CloseUpgradePanel()
    {
        panels.SetActive(false);
        upgradePanel.gameObject.SetActive(false);
    }
}