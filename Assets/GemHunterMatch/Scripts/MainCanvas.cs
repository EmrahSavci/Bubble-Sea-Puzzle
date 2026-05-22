using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Match3;

public class MainCanvas : MonoBehaviour
{
    public static MainCanvas Instance;

    public Button PlayButton;
    [Space(10)]
    [Header("Panels")]
    public GameObject MainMenuPanel;
    public GameObject LevelSelectPanel;
    public GameObject WinPanel;
    public GameObject LosePanel;
    public GameObject ShopPanel;
    public GameObject ShopButtonPanel;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }
    void Start()
    {
       // PlayButton.onClick.AddListener(GotoLevelSelectScene);
    }

    public void NextLevel()
    {
       UIHandler.Instance.FadeOut(() =>
        {
            UIHandler.Instance.CurrentLevel = PlayerPrefs.GetInt(GameData.Instance.LevelIndexKey, 1);
            SceneManager.LoadScene("Level" + PlayerPrefs.GetInt(GameData.Instance.LevelIndexKey, 1).ToString());
        });
        
       // LevelData.Instance.NextLevel();
    }
    public void GotoLevelSelectScene(string levelName)
    {
        UIHandler.Instance.FadeOut(() =>
        {
            GameManager.Instance.MainMenuOpened();
            SceneManager.LoadScene(levelName);
        });
      
    }
    public void RestartLevel()
    {
        UIHandler.Instance.FadeOut(() =>
        {
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        });
    }
    public void GoBackMainMenu()
    {
        MainMenuPanel.SetActive(false);
        ShopButtonPanel.SetActive(false);
        LevelSelectPanel.SetActive(true);
        SceneManager.LoadScene("Main");
    }
    public void WinOrLose(bool winOrLose)
    {
        if (winOrLose)
            Win();
        else
            Lose();
    }
    public void Win()
    {
        WinPanel.SetActive(true);
        LosePanel.SetActive(false);
    }
    public void Lose()
    {
        LosePanel.SetActive(true);
        WinPanel.SetActive(false);
    }
    public void WatchRewardAds()
    {
        RewardAds.instance.callback += ExtraRemaininMove;
        RewardAds.instance.ShowRewardedAd();
    }
    public void ExtraRemaininMove()
    {
        LevelData.Instance.ContinueLevel();
        LosePanel.SetActive(false);
        RewardAds.instance.callback -= ExtraRemaininMove;
    }
}
