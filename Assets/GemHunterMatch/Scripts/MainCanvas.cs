using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Match3;
using TMPro;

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
    public GameObject NotLifePanel;
    public CanvasGameUI CanvasGameUI;
    public GameObject GameInPanel;
    [Header("Button Panels")]
    public GameObject ButtonPanels;
    public Animator TopHeaderAnimator;
    public Animator BottomHeaderAnimator;
    [Space(10)]
    [Header("Texts")]
    [SerializeField] private Text coinCountText;
    [SerializeField] private Text liveCountText;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    //Menu sahnesine geçildiğinde buton panellerini açar.
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if(scene.name=="Main")
        {
            
            ButtonPanels.SetActive(true);
            TopHeaderAnimator.Play("Top");
            BottomHeaderAnimator.Play("Top");
            
        }
        
    }
    //Oyun sahnesine geçildiğinde buton panellerini kapatır.
    public void CloseButtonPanels()
    {
        TopHeaderAnimator.Play("Down");
        BottomHeaderAnimator.Play("Down");
    }

    //Shop paneli kapatıldığında üst bar kapanır.
    public void CloseTopPanels()
    {
        if(SceneManager.GetActiveScene().name != "Main")
        TopHeaderAnimator.Play("Down");
        
    }
    public void OpenTopPanel()
    {
        
        TopHeaderAnimator.Play("Top");
    }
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
        UpdateTopBarData();
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }
    public void OpenGameUI(bool enable)
    {
        CanvasGameUI.gameObject.SetActive(enable);
        UpdateTopBarData();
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
        //GameManager.Instance.MainMenuOpened();
        if(levelName== "Main"  || levelName=="Level_Select")
        {
            GameInPanel.gameObject.SetActive(false);
        }

        SceneManager.LoadScene(levelName);
        //UIHandler.Instance.FadeOut(() =>
        //{

        //    SceneManager.LoadScene(levelName);
        //});

    }
    public void RestartLevel()
    {
        GameManager.Instance.LoseLife();
        UIHandler.Instance.FadeOut(() =>
        {
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            
        });
    }
    public void GoBackMainMenu()
    {
        MainMenuPanel.SetActive(false);
        ShopButtonPanel.SetActive(false);
        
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
    public void UpdateTopBarData()
    {
        coinCountText.text = GameManager.Instance.Coins.ToString();
        liveCountText.text = PlayerPrefs.GetInt(GameManager.Instance.gameData.LiveKey,5).ToString();// GameManager.Instance.Lives.ToString();
       // m_StarLabel.text = GameManager.Instance.Stars.ToString();
    }
    public void ShowLifePanel()
    {
        NotLifePanel.SetActive(true);
    }
    
    public void ButtonSoundPlay()
    {
        SoundManager.Instance.PlayButtonClickSound();
    }
    public void PlayButtonClickSound()
    {
        SoundManager.Instance.PlayPopUp();
    }
}
