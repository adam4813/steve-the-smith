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
        if (oreButton.enabled)
        {
            oreButton.image.color = selected ? Color.yellow : Color.white;
        }
    }

    public void UpdateOreCount()
    {
        var oreCount = GameManager.Instance.GetOreCount(OreSo);
        oreCountText.text = oreCount.ToString();
        oreButton.image.color = oreCount == 0 ? Color.red : Color.white;
        oreButton.enabled = oreCount > 0;
    }
}