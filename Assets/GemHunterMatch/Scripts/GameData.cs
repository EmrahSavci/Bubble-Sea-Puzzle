using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    public string CoinKey = "Coin";
    public string LiveKey = "Live";
    public string StarKey = "Star";

    public string LevelIndexKey = "LevelIndex";
    public string RemoveAdsKey = "RemoveAds";


    private void Awake()
    {
        Instance = this;
    }
    
}
