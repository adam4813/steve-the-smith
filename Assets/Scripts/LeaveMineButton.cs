using UnityEngine;
using UnityEngine.UI;

public class LeaveMineButton : MonoBehaviour
{
    [SerializeField] private Button leaveMineButton;
    void Start()
    {
        leaveMineButton.onClick.AddListener(GameManager.Instance.LeaveMine);
    }
}
