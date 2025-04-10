using UnityEngine;
using UnityEngine.UI;

public class ConfirmLeavePanel : MonoBehaviour
{
    [SerializeField] private Button yesButton;
    [SerializeField] private Button cancelButton;

    private void Start()
    {
        yesButton.onClick.AddListener(() =>
        {
            UIManager.Instance.PlayClickSound();
            SceneSwitcher.Instance.GoToShop();
        });
        cancelButton.onClick.AddListener(() =>
        {
            UIManager.Instance.PlayClickSound();
            gameObject.SetActive(false);
        });
    }
}
