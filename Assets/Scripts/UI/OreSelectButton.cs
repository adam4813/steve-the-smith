using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OreSelectButton : MonoBehaviour
{
    [SerializeField] private Image oreImage;
    [SerializeField] private Button oreButton;
    [SerializeField] private TMP_Text oreCountText;

    public OreScriptableObject OreSo { get; private set; }

    public Button OreButton => oreButton;

    public void SetOreScriptableObject(OreScriptableObject oreSo)
    {
        OreSo = oreSo;
        oreImage.sprite = oreSo.oreSprite;
        UpdateOreCount();
    }

    public void SetSelected(bool selected)
    {
        if (oreButton.interactable)
        {
            oreButton.image.color = selected ? Color.yellow : Color.white;
        }
    }

    public void UpdateOreCount()
    {
        var oreCount = GameManager.Instance.GetOreCount(OreSo);
        oreCountText.text = oreCount.ToString();
        if (oreButton.image.color == Color.yellow)
        {
            oreButton.image.color = oreCount > 0 ? Color.yellow : Color.red;
        }
        else
        {
            oreButton.image.color = oreCount == 0 ? Color.red : Color.white;
        }

        oreButton.interactable = oreCount > 0;
    }
}