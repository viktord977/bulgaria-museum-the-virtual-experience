using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class MusicPersistent : MonoBehaviour
{
    private static MusicPersistent instance;

    [Header("Persist between scenes")]
    [SerializeField] private bool dontDestroyOnLoad = true;

    [Header("Remember position between scenes")]
    [SerializeField] private bool rememberTime = true;

    [Tooltip("Unique key if you have multiple tracks.")]
    [SerializeField] private string prefsKey = "music_time";

    private AudioSource src;

    private void Awake()
    {
        src = GetComponent<AudioSource>();

        // Singleton: keep only one music player
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        if (dontDestroyOnLoad)
            DontDestroyOnLoad(gameObject);

        // Restore time (if we have it)
        if (rememberTime)
        {
            float t = PlayerPrefs.GetFloat(prefsKey, 0f);
            if (src.clip != null && t > 0f && t < src.clip.length)
                src.time = t;
        }

        if (!src.isPlaying)
            src.Play();

        // Save time whenever we change scenes
        SceneManager.activeSceneChanged += OnActiveSceneChanged;
    }

    private void OnDestroy()
    {
        if (instance == this)
            SceneManager.activeSceneChanged -= OnActiveSceneChanged;
    }

    private void Update()
    {
        // Keep saving occasionally (safe if app crashes)
        if (rememberTime && src.isPlaying && src.clip != null)
            PlayerPrefs.SetFloat(prefsKey, src.time);
    }

    private void OnApplicationPause(bool pause)
    {
        if (rememberTime && pause && src.clip != null)
        {
            PlayerPrefs.SetFloat(prefsKey, src.time);
            PlayerPrefs.Save();
        }
    }

    private void OnApplicationQuit()
    {
        if (rememberTime && src.clip != null)
        {
            PlayerPrefs.SetFloat(prefsKey, src.time);
            PlayerPrefs.Save();
        }
    }

    private void OnActiveSceneChanged(Scene oldScene, Scene newScene)
    {
        if (rememberTime && src.clip != null)
        {
            PlayerPrefs.SetFloat(prefsKey, src.time);
            PlayerPrefs.Save();
        }
    }
}