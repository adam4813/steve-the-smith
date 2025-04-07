using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct IngotIngredient
{
    public OreScriptableObject ore;
    public int amount;
}

[CreateAssetMenu(fileName = "NewIngot", menuName = "ScriptableObjects/Ingot", order = 1)]
public class IngotScriptableObject : ScriptableObject
{
    public string ingotName;
    public Sprite ingotSprite;
    public int ingotValue;
    public List<IngotIngredient> ingredients;
}