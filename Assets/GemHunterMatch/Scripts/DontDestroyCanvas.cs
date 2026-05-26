using UnityEngine;
using UnityEngine.SceneManagement;

public class DontDestroyCanvas : MonoBehaviour
{
    public static DontDestroyCanvas Instance { get; private set; }

    [SerializeField] private Canvas canvas;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (canvas == null)
                canvas = GetComponent<Canvas>();

            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            AssignMainCamera();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AssignMainCamera();
    }

    private void AssignMainCamera()
    {
        if (canvas == null)
            canvas = GetComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceCamera;

        Camera mainCamera = Camera.main;

        if (mainCamera != null)
        {
            canvas.worldCamera = mainCamera;
        }
        else
        {
            Debug.LogWarning("Main Camera bulunamadı");
        }
    }
}
