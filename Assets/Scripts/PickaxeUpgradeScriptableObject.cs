using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct IngotUpgradeCost
{
    public IngotScriptableObject ingotSo;
    public int count;
}

[CreateAssetMenu(fileName = "NewPickaxeUpgrade", menuName = "ScriptableObjects/PickaxeUpgrade")]
public class PickaxeUpgradeScriptableObject : ScriptableObject
{
    public string upgradeName;
    public int upgradeLevel;
    public int upgradeCost;
    public int maxDurability;
    public List<IngotUpgradeCost> ingotUpgradeCosts;
}