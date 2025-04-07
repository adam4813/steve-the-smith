using UnityEngine;

[CreateAssetMenu(fileName = "NewIngot", menuName = "ScriptableObjects/Ingot", order = 1)]
public class IngotScriptableObject : ScriptableObject
{
    public string ingotName;
    public Sprite ingotSprite;
    public int ingotValue;
    public int oreCount;
}