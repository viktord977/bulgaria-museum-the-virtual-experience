using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;

    [Header("Playlist")]
    [SerializeField] private List<AudioClip> tracks = new List<AudioClip>();

    [Header("Playback")]
    [SerializeField] private bool playOnStart = true;
    [SerializeField] private bool loopPlaylist = true;
    [SerializeField] private bool shuffle = false;
    [SerializeField] private bool noRepeatUntilAllPlayed = true;

    [Header("First launch delay (one time ever)")]
    [SerializeField] private float firstLaunchDelaySeconds = 10f;
    [SerializeField] private string firstLaunchPrefsKey = "music_first_launch_delay_used_v1";

    private AudioSource src;
    private int index = 0;
    private List<int> shuffleBag = new List<int>();
    private bool started = false;

    private void Awake()
    {
        // Singleton + persist across scenes
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        src = GetComponent<AudioSource>();
        src.playOnAwake = false;
        src.loop = false;

        if (shuffle && noRepeatUntilAllPlayed)
            RefillShuffleBag();
    }

    private void Start()
    {
        if (!playOnStart) return;
        if (tracks.Count == 0)
        {
            Debug.LogWarning("MusicManager: No tracks assigned.");
            return;
        }

        // Always start from beginning each app launch
        index = Mathf.Clamp(index, 0, tracks.Count - 1);
        src.clip = tracks[index];
        src.time = 0f;

        bool delayAlreadyUsed = PlayerPrefs.GetInt(firstLaunchPrefsKey, 0) == 1;

        if (!delayAlreadyUsed && firstLaunchDelaySeconds > 0f)
        {
            // Mark immediately so it won't re-delay if scene reloads
            PlayerPrefs.SetInt(firstLaunchPrefsKey, 1);
            PlayerPrefs.Save();

            Invoke(nameof(StartPlayback), firstLaunchDelaySeconds);
        }
        else
        {
            StartPlayback();
        }
    }

    private void Update()
    {
        if (!started) return;

        // Auto-advance when track ends
        if (!src.isPlaying && src.clip != null && src.time > 0f)
            Next();
    }

    private void StartPlayback()
    {
        if (started) return;
        started = true;
        if (src.clip != null)
            src.Play();
    }

    public void Next()
    {
        if (tracks.Count == 0) return;

        if (shuffle)
        {
            if (noRepeatUntilAllPlayed)
            {
                if (shuffleBag.Count == 0) RefillShuffleBag();
                index = shuffleBag[0];
                shuffleBag.RemoveAt(0);
            }
            else
            {
                index = Random.Range(0, tracks.Count);
            }
        }
        else
        {
            index++;
            if (index >= tracks.Count)
            {
                if (!loopPlaylist) return;
                index = 0;
            }
        }

        PlayIndex(index);
    }

    public void Previous()
    {
        if (tracks.Count == 0) return;

        index--;
        if (index < 0)
            index = loopPlaylist ? tracks.Count - 1 : 0;

        PlayIndex(index);
    }

    private void PlayIndex(int i)
    {
        started = true;
        src.clip = tracks[i];
        src.time = 0f;
        src.Play();
    }

    private void RefillShuffleBag()
    {
        shuffleBag.Clear();
        for (int i = 0; i < tracks.Count; i++)
            shuffleBag.Add(i);

        for (int i = 0; i < shuffleBag.Count; i++)
        {
            int j = Random.Range(i, shuffleBag.Count);
            (shuffleBag[i], shuffleBag[j]) = (shuffleBag[j], shuffleBag[i]);
        }
    }

    // Optional: for testing in Editor
    [ContextMenu("Reset First-Launch Delay Flag")]
    private void ResetFirstLaunchDelayFlag()
    {
        PlayerPrefs.DeleteKey(firstLaunchPrefsKey);
        PlayerPrefs.Save();
        Debug.Log("Reset first-launch delay flag.");
    }
}