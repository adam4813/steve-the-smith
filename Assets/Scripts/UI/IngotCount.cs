using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IngotCount : MonoBehaviour
{
    [SerializeField] private Image ingotImage;
    [SerializeField] private TMP_Text ingotCountText;
    private IngotScriptableObject ingotScriptableObject;

    public void SetIngotScriptableObject(IngotScriptableObject ingot)
    {
        ingotScriptableObject = ingot;
        ingotImage.sprite = ingot.ingotSprite;
        UpdateIngotCount();
    }

    public void UpdateIngotCount()
    {
        var ingotCount = GameManager.Instance.GetIngotCount(ingotScriptableObject);
        ingotCountText.text = ingotCount.ToString();
    }
}
