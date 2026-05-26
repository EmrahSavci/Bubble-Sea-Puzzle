using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Match3;

public class LevelSelect : MonoBehaviour
{
    [SerializeField] private string levelName = "Level";
    [SerializeField] private int levelIndex = 1;
    [SerializeField] private TextMeshProUGUI level_Text;
    [SerializeField] private GameObject clockImage;
    [SerializeField] private Sprite greenSprite;
    [SerializeField] private Sprite yellowSprite;
    [SerializeField] private Sprite redSprite;
    [SerializeField] private Image buttonImage;
    [SerializeField] private Button button;
    [SerializeField] private GameObject levelScenePanel;
    private void Start()
    {
        button = GetComponent<Button>();
        buttonImage = GetComponent<Image>();
        button.onClick.RemoveAllListeners();
        levelScenePanel = MainCanvas.Instance.LevelSelectPanel;
        button.onClick.AddListener(LoadScene);
        
    }
    private void OnEnable()
    {
        CheckLevel();
    }
    public void CheckLevel()
    {
        if(levelIndex==1 ||  levelIndex <= PlayerPrefs.GetInt("LevelIndex", 1))
        {
            clockImage.SetActive(false);
            level_Text.gameObject.SetActive(true);
            level_Text.text=levelIndex.ToString();
            
            buttonImage.sprite = greenSprite;
            button.interactable = true;

        }
        if(levelIndex==PlayerPrefs.GetInt("LevelIndex",1) && levelIndex!=1)
        {
            clockImage.SetActive(false);
            level_Text.gameObject.SetActive(true);
            level_Text.text = levelIndex.ToString();
            
            buttonImage.sprite = yellowSprite;
            button.interactable = true;
        }
        else if(levelIndex > PlayerPrefs.GetInt("LevelIndex", 1))
        {
            clockImage.SetActive(true);
            level_Text.gameObject.SetActive(false);
            level_Text.text = levelIndex.ToString();

            buttonImage.sprite = redSprite;
            
        }
    }
    void LoadScene()
    {
        Debug.Log("Level seçildi: " + gameObject.name);
        if (PlayerPrefs.GetInt(GameData.Instance.LevelIndexKey, 1) >= levelIndex)
        {

            Debug.Log("Level seçildi giriliyor: " + gameObject.name);
               // levelScenePanel.gameObject.SetActive(false);
                UIHandler.Instance.CurrentLevel = levelIndex;
                SceneManager.LoadScene(levelName);
            

        }

    }
}
