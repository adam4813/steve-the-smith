using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IngotSelectButton : MonoBehaviour
{
    [SerializeField] private Image ingotImage;
    [SerializeField] private Button ingotButton;
    [SerializeField] private TMP_Text ingotCountText;

    public IngotScriptableObject IngotSo { get; private set; }

    public Button IngotButton => ingotButton;

    public void SetIngotScriptableObject(IngotScriptableObject ingotSo)
    {
        IngotSo = ingotSo;
        ingotImage.sprite = ingotSo.ingotSprite;
        UpdateIngotCount();
    }

    public void SetSelected(bool selected)
    {
        if (ingotButton.interactable)
        {
            ingotButton.image.color = selected ? Color.yellow : Color.white;
        }
    }

    public void UpdateIngotCount()
    {
        var ingotCount = GameManager.Instance.GetIngotCount(IngotSo);
        ingotCountText.text = ingotCount.ToString();
        if (ingotButton.image.color == Color.yellow)
        {
            ingotButton.image.color = ingotCount > 0 ? Color.yellow : Color.red;
        }
        else
        {
            ingotButton.image.color = ingotCount == 0 ? Color.red : Color.white;
        }
        ingotButton.interactable = ingotCount > 0;
    }
}