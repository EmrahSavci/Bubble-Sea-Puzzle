using Match3;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LosePanel : MonoBehaviour
{
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menulButton;
    [SerializeField] private Button levelsButton;
    [SerializeField] private Button rewardAdsButton;
    [SerializeField] private Button rewardLiveAdsButton;

    void Start()
    {
        restartButton.onClick.AddListener(RestartLevel);
        menulButton.onClick.AddListener(GoBackMainMenu);
        levelsButton.onClick.AddListener(() => GotoLevelSelectScene("LevelSelect"));
        rewardAdsButton.onClick.AddListener(WatchRewardAds);
        rewardLiveAdsButton.onClick.AddListener(WatchLiveRewardAds);
    }
    void OnDestroy()
    {
        restartButton.onClick.RemoveListener(RestartLevel);
        menulButton.onClick.RemoveListener(GoBackMainMenu);
        levelsButton.onClick.RemoveListener(() => GotoLevelSelectScene("LevelSelect"));
        rewardAdsButton.onClick.RemoveListener(WatchRewardAds);
        rewardLiveAdsButton.onClick.RemoveListener(WatchLiveRewardAds);
    }
    private void OnEnable()
    {
       ControlLiveCount();
    }
    void ControlLiveCount()
    {
        if (GameManager.Instance.Lives > 0)
        {
            rewardAdsButton.gameObject.SetActive(true);
            rewardLiveAdsButton.gameObject.SetActive(false);
            restartButton.interactable = true;
        }
        else
        {
            rewardAdsButton.gameObject.SetActive(true);
            rewardLiveAdsButton.gameObject.SetActive(true);
            restartButton.interactable = false;
        }
    }
    public void GotoLevelSelectScene(string levelName)
    {
        SceneManager.LoadScene(levelName);
       

    }
    public void RestartLevel()
    {
        GameManager.Instance.LoseLife();
        gameObject.SetActive(false);
        MainCanvas.Instance.CloseTopPanels();
        UIHandler.Instance.FadeOut(() =>
        {

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        });
    }
    public void GoBackMainMenu()
    {
        
       
        gameObject.SetActive(false);
        SceneManager.LoadScene("Main");
    }
    public void WatchRewardAds()
    {
        RewardAds.instance.callback += ExtraRemaininMove;
        RewardAds.instance.ShowRewardedAd();
    }
    public void ExtraRemaininMove()
    {
        LevelData.Instance.ContinueLevel();
        gameObject.SetActive(false);
        RewardAds.instance.callback -= ExtraRemaininMove;
    }
    public void WatchLiveRewardAds()
    {
        RewardAds.instance.callback += RewardLive;
        RewardAds.instance.ShowRewardedAd();
    }


    public void RewardLive()
    {
        GameManager.Instance.AddLive(1);
        ControlLiveCount();
        RewardAds.instance.callback -= RewardLive;
    }
    public void ButtonSoundPlay()
    {
        SoundManager.Instance.PlayButtonClickSound();
    }
}
