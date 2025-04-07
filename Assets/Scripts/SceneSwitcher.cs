using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Eflatun.SceneReference;

public class SceneSwitcher : MonoBehaviour
{
    [SerializeField] private SceneReference mineScene;
    [SerializeField] private SceneReference mainMenuScene;
    [SerializeField] private SceneReference shopScene;

    public static SceneSwitcher Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void GoToMainMenu()
    {
        StartCoroutine(LoadMainMenuScene());
    }

    public void GoToMine()
    {
        StartCoroutine(LoadMineScene());
    }

    public void GoToShop()
    {
        StartCoroutine(LoadShopScene());
    }

    private IEnumerator LoadMineScene()
    {
        GameManager.Instance.SaveState();
        var sceneLoaded = SceneManager.LoadSceneAsync(mineScene.Name);

        while (sceneLoaded is { isDone: false })
        {
            yield return null;
        }

        GameManager.Instance.InitMine();
        GameManager.Instance.InitGameUI();
    }

    private IEnumerator LoadMainMenuScene()
    {
        GameManager.Instance.SaveState();
        var sceneLoaded = SceneManager.LoadSceneAsync(mainMenuScene.Name);

        while (sceneLoaded is { isDone: false })
        {
            yield return null;
        }
    }

    private IEnumerator LoadShopScene()
    {
        GameManager.Instance.ClearMineOre();
        GameManager.Instance.SetDurability(GameManager.Instance.MaxDurability);
        GameManager.Instance.SaveState();
        var sceneLoaded = SceneManager.LoadSceneAsync(shopScene.Name);

        while (sceneLoaded is { isDone: false })
        {
            yield return null;
        }

        GameManager.Instance.InitGameUI();
    }
}