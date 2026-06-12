using UnityEngine;
using Firebase;
using Firebase.Messaging;
using Firebase.Extensions;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif
public class FirebaseNotificationManager : MonoBehaviour
{
    public static FirebaseNotificationManager Instance;

    private string fcmToken;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS"))
        {
            Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS");
        }
#endif
    }

    private async void Start()
    {
        var dependencyStatus = await FirebaseApp.CheckAndFixDependenciesAsync();

        if (dependencyStatus == DependencyStatus.Available)
        {
            Debug.Log("Firebase hazır.");

            FirebaseMessaging.TokenReceived += OnTokenReceived;
            FirebaseMessaging.MessageReceived += OnMessageReceived;

            string token = await FirebaseMessaging.GetTokenAsync();
            Debug.Log("FCM TOKEN: " + token);

            await FirebaseMessaging.SubscribeAsync("all_players");
            Debug.Log("all_players topic aboneliği tamamlandı.");
        }
        else
        {
            Debug.LogError("Firebase bağımlılık hatası: " + dependencyStatus);
        }
    }

    private void OnTokenReceived(object sender, TokenReceivedEventArgs token)
    {
        Debug.Log("TokenReceived: " + token.Token);
    }

    private void OnMessageReceived(object sender, MessageReceivedEventArgs e)
    {
        Debug.Log("Firebase mesajı geldi.");

        if (e.Message.Notification != null)
        {
            Debug.Log("Başlık: " + e.Message.Notification.Title);
            Debug.Log("Mesaj: " + e.Message.Notification.Body);
        }

        foreach (var data in e.Message.Data)
        {
            Debug.Log("Data: " + data.Key + " = " + data.Value);
        }
    }
}