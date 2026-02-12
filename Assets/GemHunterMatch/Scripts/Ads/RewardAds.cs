using UnityEngine;
using GoogleMobileAds;
using GoogleMobileAds.Api;
using System;



    public class RewardAds : MonoBehaviour
    {

        public static RewardAds instance;
        // These ad units are configured to always serve test ads.
        private RewardedAd rewardedAd;
   public Action callback;
#if UNITY_ANDROID
     [SerializeField] private string adUnitId; 
#elif UNITY_IOS
   [SerializeField] private string adUnitId; 
#else
    private string adUnitId = "unexpected_platform";

#endif

 public bool isSuccess = false;
    private void Awake()
    {
        instance = this;
    }
    void Start()
        {
            // Google Ads ba�lat
            MobileAds.Initialize(initStatus => {
                Debug.Log("AdMob initialized.");
               
            });
        LoadRewardedAd();
    }

        public void LoadRewardedAd()
        {
            AdRequest adRequest = new AdRequest();

            RewardedAd.Load(adUnitId, adRequest, (RewardedAd ad, LoadAdError error) =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogError("Failed to load rewarded ad: " + error);
                    return;
                }

                Debug.Log("Rewarded ad loaded.");
                rewardedAd = ad;

                // Olay dinleyicilerini ata
               
            });
        RegisterReloadHandler(rewardedAd);
        }

        public void ShowRewardedAd()
        {
             isSuccess = false;
           
            if (rewardedAd != null && rewardedAd.CanShowAd())
            {
                rewardedAd.Show((Reward reward) =>
                {
                    Debug.Log($"User earned reward: {reward.Amount} {reward.Type}");
                     isSuccess = true;
            callback?.Invoke();
                    LoadRewardedAd();
                    // GiveRewardToPlayer();
                });
            }
            else
            {
            LoadRewardedAd();
            Debug.Log("Rewarded ad is not ready.");
            }

        }

    private void RegisterReloadHandler(RewardedAd ad)
    {
        // Raised when the ad closed full screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Rewarded Ad full screen content closed.");

           
            LoadRewardedAd();
        };
        // Raised when the ad failed to open full screen content.
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Rewarded ad failed to open full screen content " +
                           "with error : " + error);

            // Reload the ad so that we can show another as soon as possible.
            LoadRewardedAd();
        };
    }
}

