using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Plays a greeting the first time the visitor reaches it after starting the program.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class PlayAudioOnceEver : MonoBehaviour
{
    [Header("Unique ID (must be unique per clip)")]
    [SerializeField] private string uniqueKey = "intro_greeting_v1";

    [Header("Playback")]
    [SerializeField] private bool playOnStart = true;
    [SerializeField] private float delaySeconds = 0f;
    [SerializeField] private AudioClip bulgarianClip;

    // Cleared on every program start, so each new visit is greeted again.
    private static readonly HashSet<string> played = new HashSet<string>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetPlayed()
    {
        played.Clear();
    }

    private void Start()
    {
        AudioSource source = GetComponent<AudioSource>();

        // The source must not start by itself, or both languages could be heard.
        source.Stop();

        if (!playOnStart || played.Contains(uniqueKey)) return;

        if (UiLocalizer.IsBulgarian && bulgarianClip != null)
            source.clip = bulgarianClip;

        if (source.clip == null) return;

        played.Add(uniqueKey);

        if (delaySeconds > 0f) source.PlayDelayed(delaySeconds);
        else source.Play();
    }
}
