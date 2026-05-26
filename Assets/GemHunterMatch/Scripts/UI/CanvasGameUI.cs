using Match3;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CanvasGameUI : MonoBehaviour
{
    public static CanvasGameUI Instance { get; private set; }
    [Header("Top UI")]
    [SerializeField] private Text levelText;
    [SerializeField] private Text moveText;
    [SerializeField] private Transform goalContainer;
    [SerializeField] private GoalItemUI goalItemPrefab;

    [Header("Bottom UI")]
    [SerializeField] private Transform boosterContainer;
    [SerializeField] private BoosterButtonUI boosterButtonPrefab;

    private readonly Dictionary<int, GoalItemUI> goalItems = new();
    private readonly List<BoosterButtonUI> boosterButtons = new();

    private int selectedBoosterIndex = -1;

    [Header("Match Fly Effect")]
    [SerializeField] private RectTransform effectLayer;
    [SerializeField] private Image flyingIconPrefab;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private float flyDuration = 0.45f;
    void Awake()
    {
       
        Instance = this;
    }

    public void RefreshUI()
    {
        BuildTopBar();
        BuildBottomBar();
        LevelData.Instance.OnGoalChanged += OnGoalChanged;
        LevelData.Instance.OnMoveHappened += OnMoveHappened;
    }
    private void OnDestroy()
    {
        if (LevelData.Instance == null) return;

        LevelData.Instance.OnGoalChanged -= OnGoalChanged;
        LevelData.Instance.OnMoveHappened -= OnMoveHappened;
    }

    private void BuildTopBar()
    {
        levelText.text =UIHandler.Instance.CurrentLevel.ToString();
        moveText.text = LevelData.Instance.RemainingMove.ToString();

        foreach (Transform child in goalContainer)
            Destroy(child.gameObject);

        goalItems.Clear();

        foreach (var goal in LevelData.Instance.Goals)
        {
            GoalItemUI item = Instantiate(goalItemPrefab, goalContainer);

            item.SetIcon(goal.Gem.UISprite);
            item.SetCount(goal.Count);
            item.SetCompleted(false);

            goalItems[goal.Gem.GemType] = item;
        }
    }

    private void OnGoalChanged(int gemType, int newAmount)
    {
        if (!goalItems.TryGetValue(gemType, out GoalItemUI item))
            return;

        if (newAmount <= 0)
        {
            item.SetCompleted(true);
        }
        else
        {
            item.SetCount(newAmount);
            item.SetCompleted(false);
        }
    }

    private void OnMoveHappened(int remainingMove)
    {
        moveText.text = remainingMove.ToString();
    }

    private void BuildBottomBar()
    {
        foreach (Transform child in boosterContainer)
            Destroy(child.gameObject);

        boosterButtons.Clear();

        for (int i = 0; i < GameManager.Instance.BonusItems.Count; i++)
        {
            int index = i;
            var bonusData = GameManager.Instance.BonusItems[index];

            BoosterButtonUI buttonUI = Instantiate(boosterButtonPrefab, boosterContainer);

            buttonUI.SetIcon(bonusData.Item.DisplaySprite);
            buttonUI.SetCount(GetBoosterAmount(index));
            buttonUI.SetSelected(false);

            buttonUI.Button.onClick.AddListener(() =>
            {
                OnBoosterClicked(index);
            });

            boosterButtons.Add(buttonUI);
        }

        RefreshBottomBar();
    }

    #region Booster Logic
    private void OnBoosterClicked(int index)
    {
        int amount = GetBoosterAmount(index);

        if (amount <= 0)
        {
            selectedBoosterIndex = -1;
            GameManager.Instance.ActivateBonusItem(null);
            RefreshBoosterSelection();
            RefreshBottomBar();
            return;
        }

        if (selectedBoosterIndex == index)
        {
            selectedBoosterIndex = -1;
            GameManager.Instance.ActivateBonusItem(null);

            if (LevelData.Instance != null)
                LevelData.Instance.DarkenBackground(false);

            GameManager.Instance.CloseEffect();

            RefreshBoosterSelection();
            RefreshBottomBar();
            return;
        }

        selectedBoosterIndex = index;

        var bonusData = GameManager.Instance.BonusItems[index];
        GameManager.Instance.ActivateBonusItem(bonusData.Item);

        if (LevelData.Instance != null)
            LevelData.Instance.DarkenBackground(true);

        RefreshBoosterSelection();
        RefreshBottomBar();
    }

    private void RefreshBoosterSelection()
    {
        for (int i = 0; i < boosterButtons.Count; i++)
            boosterButtons[i].SetSelected(i == selectedBoosterIndex);
    }

    public void RefreshBottomBar()
    {
        for (int i = 0; i < boosterButtons.Count; i++)
        {
            int amount = GetBoosterAmount(i);

            boosterButtons[i].SetCount(amount);
           // boosterButtons[i].Button.interactable = amount > 0;
        }
    }

    private int GetBoosterAmount(int index)
    {
        return PlayerPrefs.GetInt(GetBoosterKey(index), 0);
    }
    public void OnBoosterUsed()
    {
        if (selectedBoosterIndex < 0)
            return;

        int usedIndex = selectedBoosterIndex;

        

        selectedBoosterIndex = -1;

        //GameManager.Instance.ActivateBonusItem(null);

        if (LevelData.Instance != null)
            LevelData.Instance.DarkenBackground(false);

        GameManager.Instance.CloseEffect();

        RefreshBoosterSelection();
        RefreshBottomBar();
    }
    private string GetBoosterKey(int index)
    {
        return GameManager.Instance.BonusItems[index].Item.DisplaySprite.name;
    }

   
    private void SetBoosterAmount(int index, int amount)
    {
        amount = Mathf.Max(0, amount);

        PlayerPrefs.SetInt(GetBoosterKey(index), amount);
        PlayerPrefs.Save();
    }
    #endregion
    #region Match Fly Effect
    public void PlayMatchFlyEffect(Gem gem)
    {
        if (gem == null) return;
        if (!goalItems.TryGetValue(gem.GemType, out GoalItemUI targetGoal)) return;

        if (worldCamera == null)
            worldCamera = Camera.main;

        Vector3 screenStart = worldCamera.WorldToScreenPoint(gem.transform.position);
        Vector3 screenTarget = RectTransformUtility.WorldToScreenPoint(null, targetGoal.IconRect.position);

        Image icon = Instantiate(flyingIconPrefab, effectLayer);
        icon.sprite = gem.UISprite;
        icon.gameObject.SetActive(true);

        RectTransform iconRect = icon.rectTransform;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            effectLayer,
            screenStart,
            null,
            out Vector2 startLocal
        );

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            effectLayer,
            screenTarget,
            null,
            out Vector2 targetLocal
        );

        iconRect.anchoredPosition = startLocal;

        StartCoroutine(FlyIconCoroutine(iconRect, startLocal, targetLocal));
    }

    private IEnumerator FlyIconCoroutine(RectTransform iconRect, Vector2 start, Vector2 target)
    {
        float timer = 0f;

        while (timer < flyDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / flyDuration);

            // Hafif yumuşatma
            float eased = t * t * (3f - 2f * t);

            iconRect.anchoredPosition = Vector2.Lerp(start, target, eased);
            iconRect.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 0.55f, eased);

            yield return null;
        }

        Destroy(iconRect.gameObject);
    }
    #endregion
}