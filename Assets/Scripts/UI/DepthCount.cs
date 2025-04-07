using TMPro;
using UnityEngine;

public class DepthCount : MonoBehaviour
{
    [SerializeField] private int startingDepth ;
    [SerializeField] private TMP_Text depthText;
    [SerializeField] private int portalInterval = 20;
    private GameObject player;
    private int maxDepth = -1;

    void Start()
    {
        player = FindFirstObjectByType<PlayerMovement>().gameObject;
    }

    void Update()
    {
        if (!player) return;
        var playerPosition = player.transform.position;

        maxDepth = Mathf.Min(Mathf.RoundToInt(playerPosition.y) - startingDepth, maxDepth);

        depthText.text = Mathf.Abs(maxDepth).ToString();

        UIManager.Instance.PortalButton.SetPortalCount(Mathf.FloorToInt((float)Mathf.Abs(maxDepth) / portalInterval));
    }
}
