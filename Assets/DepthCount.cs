using TMPro;
using UnityEngine;

public class DepthCount : MonoBehaviour
{
    [SerializeField] private int startingDepth ;
    [SerializeField] private TMP_Text depthText;
    private GameObject player;
    private int maxDepth = -1;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = FindFirstObjectByType<PlayerMovement>().gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        if (!player) return;
        var playerPosition = player.transform.position;

        maxDepth = Mathf.Min(Mathf.RoundToInt(playerPosition.y) - startingDepth, maxDepth);

        depthText.text = Mathf.Abs(maxDepth).ToString();
    }
}
