using UnityEngine;
using UnityEngine.UI;

public class PlayButton : MonoBehaviour
{
    [SerializeField] private Button playButton;

    private void Start()
    {
        playButton.onClick.AddListener(() =>
        {
            UIManager.Instance.PlayClickSound();
            SceneSwitcher.Instance.GoToShop();
        });
    }
}
