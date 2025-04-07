using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OreCount : MonoBehaviour
{
    [SerializeField] private Image oreImage;
    [SerializeField] private TMP_Text oreCountText;
    private OreScriptableObject oreScriptableObject;

    public void SetOreScriptableObject(OreScriptableObject ore)
    {
        oreScriptableObject = ore;
        oreImage.sprite = ore.oreSprite;
        UpdateOreCount();
    }

    public void UpdateOreCount()
    {
        var oreCount = GameManager.Instance.OreCount[oreScriptableObject];
        var mineOreCount = GameManager.Instance.MineOreCount[oreScriptableObject];

        if (mineOreCount > 0)
        {
            oreCountText.text = $"{oreCount} (+{mineOreCount})";
            return;
        }

        oreCountText.text = oreCount.ToString();
    }
}