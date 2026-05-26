using Match3;
using UnityEngine;
using UnityEngine.UI;

public class ShopPanel : MonoBehaviour
{
    [SerializeField] private Button[] buyButtons;
    [SerializeField] private int[] buttonPrice;
    [SerializeField] private ShopItemBonusItem[] shopItemBonusItems;
    [SerializeField] private int coinAmount = 100;
    [SerializeField] private int liveAmount = 1;

    private void OnEnable()
    {
        PriceControll();
    }
    void Start()
    {
       
    }
    void PriceControll()
    {
        for (int i = 0; i < buyButtons.Length; i++)
        {
            if (shopItemBonusItems[i].Price <= GameManager.Instance.Coins)
                buyButtons[i].interactable = true;
            else
                buyButtons[i].interactable= false;
        }
        
    }
    public void BuyItem(int itemIndex)
    {
        shopItemBonusItems[itemIndex].Buy();
        GameManager.Instance.ChangeCoins(-shopItemBonusItems[itemIndex].Price);
        PriceControll();
    }
    public void WatchLiveRewardAds()
    {
        RewardAds.instance.callback += RewardLive;
        RewardAds.instance.ShowRewardedAd();
    }

    public void WatchCoinRewardAds()
    {
        RewardAds.instance.callback += RewardCoin;
        RewardAds.instance.ShowRewardedAd();
    }
    public void RewardLive()
    {
        GameManager.Instance.AddLive(liveAmount);
        RewardAds.instance.callback -= RewardLive;
    }
    public void RewardCoin()
    {
        GameManager.Instance.ChangeCoins(coinAmount);
        RewardAds.instance.callback -= RewardCoin;
        PriceControll();
    }
}
