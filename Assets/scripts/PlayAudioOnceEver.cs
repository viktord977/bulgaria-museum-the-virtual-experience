using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayAudioOnceEver : MonoBehaviour
{
    [Header("Unique ID (must be unique per clip)")]
    [SerializeField] private string uniqueKey = "intro_greeting_v1";

    [Header("Playback")]
    [SerializeField] private bool playOnStart = true;
    [SerializeField] private float delaySeconds = 0f;

    [Tooltip("If true, it will mark as played even if the AudioSource/clip is missing.")]
    [SerializeField] private bool markPlayedEvenIfMissing = false;

    private AudioSource src;

    private void Awake()
    {
        src = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (!playOnStart) return;

        // Already played in the past? (even across app restarts)
        if (PlayerPrefs.GetInt(uniqueKey, 0) == 1)
            return;

        // If missing, optionally mark played anyway to avoid future attempts
        if (src == null || src.clip == null)
        {
            if (markPlayedEvenIfMissing)
            {
                PlayerPrefs.SetInt(uniqueKey, 1);
                PlayerPrefs.Save();
            }
            return;
        }

        // Mark as played immediately so it won't replay if scene reloads quickly
        PlayerPrefs.SetInt(uniqueKey, 1);
        PlayerPrefs.Save();

        if (delaySeconds > 0f) src.PlayDelayed(delaySeconds);
        else src.Play();
    }

    // Optional: call this if you want to reset for testing
    public void ResetPlayedFlag()
    {
        PlayerPrefs.DeleteKey(uniqueKey);
        PlayerPrefs.Save();
    }
}