using Match3;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;


#if UNITY_ANDROID
using Unity.Notifications.Android;
#endif

#if UNITY_IOS
using Unity.Notifications.iOS;
#endif
public class LifeTimer : MonoBehaviour
{
    public static LifeTimer Instance;
    [SerializeField] private Text lifeTimerText;
    [SerializeField] private Button addLifeButton;
    [Header("Life Timer")]
    public int Lives = 5;
    public int maxLives = 15;
    [SerializeField] private int lifeRecoverMinutes = 30;
    
    public string LifeTimerStartKey = "Life_Timer_Start";
    private Coroutine lifeTimerCoroutine;

    private void Awake()
    {
        Instance = this;
        Lives = PlayerPrefs.GetInt(GameManager.Instance.gameData.LiveKey);
        
        InitLifeSystem();
        StartCoroutine(RequestIOSNotificationPermission());
    }
    void Start()
    {
        if (Lives >= maxLives)
            addLifeButton.interactable = false;
    }

    private void InitLifeSystem()
    {
        CheckOfflineLifeReward();

        if (lifeTimerCoroutine != null)
            StopCoroutine(lifeTimerCoroutine);

        lifeTimerCoroutine = StartCoroutine(LifeTimerRoutine());

        ScheduleLifeNotification();
    }

    private IEnumerator LifeTimerRoutine()
    {
        while (true)
        {
            if (Lives >= maxLives)
            {
                ClearLifeTimer();

                UpdateLifeTimer("Full");

                yield return new WaitForSecondsRealtime(1f);
                continue;
            }

            if (!PlayerPrefs.HasKey(LifeTimerStartKey))
            {
                SaveLifeTimerStart(DateTime.UtcNow);
                ScheduleLifeNotification();
            }

            DateTime startTime = GetLifeTimerStart();
            double passedSeconds = (DateTime.UtcNow - startTime).TotalSeconds;
            double recoverSeconds = lifeRecoverMinutes * 60;

            if (passedSeconds >= recoverSeconds)
            {
                AddLiveFromTimer(1);

                if (Lives < maxLives)
                {
                    SaveLifeTimerStart(DateTime.UtcNow);
                    ScheduleLifeNotification();
                    addLifeButton.interactable = true;
                }
                else
                {
                    ClearLifeTimer();
                    CancelLifeNotification();
                    addLifeButton.interactable = false;
                }
            }
            else
            {
                double remainingSeconds = recoverSeconds - passedSeconds;
                UpdateLifeTimerUI(remainingSeconds);
            }

            yield return new WaitForSecondsRealtime(1f);
        }
    }
    private void AddLiveFromTimer(int amount)
    {
        Lives = Mathf.Min(maxLives, Lives + amount);
        
        PlayerPrefs.SetInt(GameManager.Instance.gameData.LiveKey, Lives);
        PlayerPrefs.Save();

        if (MainCanvas.Instance != null)
            MainCanvas.Instance.UpdateTopBarData();
    }
    private void CheckOfflineLifeReward()
    {
        if (Lives >= maxLives)
        {
            ClearLifeTimer();
            return;
        }

        if (!PlayerPrefs.HasKey(LifeTimerStartKey))
        {
            SaveLifeTimerStart(DateTime.UtcNow);
            return;
        }

        DateTime startTime = GetLifeTimerStart();
        double passedSeconds = (DateTime.UtcNow - startTime).TotalSeconds;
        double recoverSeconds = lifeRecoverMinutes * 60;

        if (passedSeconds < recoverSeconds)
            return;

        int earnedLives = Mathf.FloorToInt((float)(passedSeconds / recoverSeconds));

        int oldLives = Lives;
        Lives = Mathf.Min(maxLives, Lives + earnedLives);

        PlayerPrefs.SetInt(GameManager.Instance.gameData.LiveKey, Lives);

        int addedLives = Lives - oldLives;

        if (Lives >= maxLives)
        {
            ClearLifeTimer();
        }
        else
        {
            double remainingPassedSeconds = passedSeconds % recoverSeconds;
            DateTime newStartTime = DateTime.UtcNow.AddSeconds(-remainingPassedSeconds);
            SaveLifeTimerStart(newStartTime);
        }

        PlayerPrefs.Save();

        if (MainCanvas.Instance != null)
            MainCanvas.Instance.UpdateTopBarData();

        if (addedLives > 0)
        {
          GameManager.Instance.PlaySFX(GameManager.Instance.Settings.SoundSettings.LiveWinSound);
        }
    }
    public void SaveLifeTimerStart(DateTime time)
    {
        PlayerPrefs.SetString(LifeTimerStartKey, time.ToBinary().ToString());
        PlayerPrefs.Save();
    }

    private DateTime GetLifeTimerStart()
    {
        string savedTime = PlayerPrefs.GetString(LifeTimerStartKey, string.Empty);

        if (string.IsNullOrEmpty(savedTime))
            return DateTime.UtcNow;

        long binaryTime = Convert.ToInt64(savedTime);
        return DateTime.FromBinary(binaryTime);
    }

    public void ClearLifeTimer()
    {
        PlayerPrefs.DeleteKey(LifeTimerStartKey);
        PlayerPrefs.Save();
    }

    //İOS'ta bildirim izni istemek için kullanılan coroutine
    private IEnumerator RequestIOSNotificationPermission()
    {
#if UNITY_IOS
    using var request = new AuthorizationRequest(
        AuthorizationOption.Alert | AuthorizationOption.Badge | AuthorizationOption.Sound,
        true
    );

    while (!request.IsFinished)
        yield return null;
#else
        yield break;
#endif
    }
    private void UpdateLifeTimerUI(double remainingSeconds)
    {
        int minutes = Mathf.FloorToInt((float)remainingSeconds / 60f);
        int seconds = Mathf.FloorToInt((float)remainingSeconds % 60f);

        string timerText = $"{minutes:00}:{seconds:00}";

        UpdateLifeTimer(timerText);
    }
    public void UpdateLifeTimer(string timerText)
    {
        if (lifeTimerText != null)
            lifeTimerText.text = timerText;
    }

    private int GetSecondsUntilNextLife()//sonraki canın gelmesine kalan saniye
    {
        if (!PlayerPrefs.HasKey(LifeTimerStartKey))
            return lifeRecoverMinutes * 60;

        DateTime startTime = GetLifeTimerStart();
        double passedSeconds = (DateTime.UtcNow - startTime).TotalSeconds;
        double recoverSeconds = lifeRecoverMinutes * 60;
        double remainingSeconds = recoverSeconds - passedSeconds;

        return Mathf.Max(1, Mathf.CeilToInt((float)remainingSeconds));
    }

    private const string LifeNotificationChannelId = "life_notification_channel";
    private const int LifeNotificationId = 3001;
   
    public void ScheduleLifeNotification()
    {
        if (Lives >= maxLives)
            return;

        int secondsUntilNextLife = GetSecondsUntilNextLife();

#if UNITY_ANDROID
        AndroidNotificationCenter.CancelNotification(LifeNotificationId);

        var channel = new AndroidNotificationChannel()
        {
            Id = LifeNotificationChannelId,
            Name = "Life Notifications",
            Importance = Importance.Default,
            Description = "Notifications for recovered lives"
        };

        AndroidNotificationCenter.RegisterNotificationChannel(channel);

        var notification = new AndroidNotification
        {
            Title = "Canın yenilendi!",
            Text = "Yeni bir can kazandın. Oyuna devam edebilirsin!",
            FireTime = DateTime.Now.AddSeconds(secondsUntilNextLife),
            SmallIcon = "icon_0",
            LargeIcon = "icon_1"
        };

        AndroidNotificationCenter.SendNotificationWithExplicitID(
            notification,
            LifeNotificationChannelId,
            LifeNotificationId
        );
#endif

#if UNITY_IOS
        iOSNotificationCenter.RemoveScheduledNotification(LifeNotificationId.ToString());

        var timeTrigger = new iOSNotificationTimeIntervalTrigger()
        {
            TimeInterval = new TimeSpan(0, 0, secondsUntilNextLife),
            Repeats = false
        };

        var notification = new iOSNotification()
        {
            Identifier = LifeNotificationId.ToString(),
            Title = "Canın yenilendi!",
            Body = "Yeni bir can kazandın. Oyuna devam edebilirsin!",
            ShowInForeground = false,
            ForegroundPresentationOption = PresentationOption.Alert | PresentationOption.Sound,
            Trigger = timeTrigger
        };

        iOSNotificationCenter.ScheduleNotification(notification);
#endif
    }
    public void CancelLifeNotification()
    {
#if UNITY_ANDROID
        AndroidNotificationCenter.CancelNotification(LifeNotificationId);
#endif

#if UNITY_IOS
    iOSNotificationCenter.RemoveScheduledNotification(LifeNotificationId.ToString());
#endif
    }
}
