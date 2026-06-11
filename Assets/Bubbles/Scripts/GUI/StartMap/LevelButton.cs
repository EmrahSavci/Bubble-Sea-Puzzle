using Match3;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Mkey
{
    public class LevelButton : MonoBehaviour
    {
        [Header("Stars")]
        public Image LeftStar;
        public Image MiddleStar;
        public Image RightStar;
        public Sprite fullStar;
        public Sprite emptyStar;
        [Header ("Lock")]
        public Sprite ActiveButtonSprite;
        public Sprite CurrentButtonSprite;
        public Sprite LockedButtonSprite;
        public Image lockImage;

        [Header("Button")]
        public Button button;
        public Text numberText;

        [Header("Level Index")]
        public int LevelIndex;
        public bool Interactable { get; private set; }

        private void Start()
        {
            button.onClick.AddListener(GotoLevel);
        }
        public void SetButtonInfo(int levelIndex)

        {
            LevelIndex = levelIndex;
            numberText.text = levelIndex.ToString();
            if (levelIndex > PlayerPrefs.GetInt("LevelIndex", 1))
            {
                LeftStar.gameObject.SetActive(false);
                MiddleStar.gameObject.SetActive(false);
                RightStar.gameObject.SetActive(false);
                lockImage.sprite = LockedButtonSprite;
                button.interactable = false;
            }
            else if (levelIndex == PlayerPrefs.GetInt("LevelIndex", 1))
            {
                LeftStar.gameObject.SetActive(true);
                MiddleStar.gameObject.SetActive(true);
                RightStar.gameObject.SetActive(true);

                 LeftStar.sprite = emptyStar;
                 MiddleStar.sprite = emptyStar;
                 RightStar.sprite = emptyStar;
                lockImage.sprite = CurrentButtonSprite;
                button.interactable = true;
            }
            else
            {
                LeftStar.gameObject.SetActive(true);
                MiddleStar.gameObject.SetActive(true);
                RightStar.gameObject.SetActive(true);
                LeftStar.sprite = fullStar;
                MiddleStar.sprite = fullStar;
                RightStar.sprite = fullStar;
                lockImage.sprite = ActiveButtonSprite;
                button.interactable = true;
            }
        }
        internal void SetActive(bool active, int activeStarsCount, bool isPassed)
        {
            if (!fullStar)
            {
                LeftStar.gameObject.SetActive(activeStarsCount > 0 && isPassed);
                MiddleStar.gameObject.SetActive(activeStarsCount > 1 && isPassed);
                RightStar.gameObject.SetActive(activeStarsCount > 2 && isPassed);
            }
            else
            {
                LeftStar.gameObject.SetActive(isPassed);
                MiddleStar.gameObject.SetActive(isPassed);
                RightStar.gameObject.SetActive(isPassed);
                if (activeStarsCount > 0) LeftStar.sprite = fullStar;
                if (activeStarsCount > 1) MiddleStar.sprite = fullStar;
                if (activeStarsCount > 2) RightStar.sprite = fullStar;
            }
            Interactable = active || isPassed;
            if(button)   button.interactable = active || isPassed;

            if (lockImage)
            {
                lockImage.gameObject.SetActive(!isPassed);
                lockImage.sprite = (!active) ? LockedButtonSprite : ActiveButtonSprite;
            }
            if (active)
            {
               // MapController.Instance.ActiveButton = this;
            }
        }
        void GotoLevel()
        {   
            if(GameManager.Instance.Lives <= 0)
            {
                MainCanvas.Instance.ShowLifePanel();
                return;
            }

            MainCanvas.Instance.CloseButtonPanels();
            UIHandler.Instance.CurrentLevel = LevelIndex;
            SceneManager.LoadScene("Level" + LevelIndex);

        }
    }
}