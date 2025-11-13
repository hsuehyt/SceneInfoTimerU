using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SceneInfoTimerUI : MonoBehaviour
{
    public static SceneInfoTimerUI Instance { get; private set; }

    [Header("UI References")]
    public TextMeshProUGUI sceneNameText;
    public TextMeshProUGUI timeText;

    private float startTime;

    private void Awake()
    {
        // Singleton to avoid duplicates if master scene gets loaded twice
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Make this whole UI object persistent across scene loads
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        startTime = Time.time;

        // Set initial scene name
        UpdateSceneName();

        // Update name when a new scene is loaded
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateSceneName();
    }

    private void UpdateSceneName()
    {
        if (sceneNameText == null) return;
        sceneNameText.text = SceneManager.GetActiveScene().name;
    }

    private void Update()
    {
        if (timeText == null) return;

        float elapsed = Time.time - startTime;

        int hours = (int)(elapsed / 3600f);
        int minutes = (int)(elapsed / 60f) % 60;
        int seconds = (int)elapsed % 60;

        timeText.text = string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
    }
}
