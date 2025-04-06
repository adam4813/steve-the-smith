using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "NewOre", menuName = "ScriptableObjects/Ore")]
public class OreScriptableObject : ScriptableObject
{
    public string oreName;
    public Sprite oreSprite;
    public int oreValue;
    public int requiredMineDepth;
    public int hardness;
    public float spawnChance;
    public TileBase tile;
}