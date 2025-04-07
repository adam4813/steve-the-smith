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
        var oreCount = GameManager.Instance.GetOreCount(oreScriptableObject);
        oreCountText.text = oreCount.ToString();
    }
}