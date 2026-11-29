using System.Collections.Generic;
using UnityEngine;

public class ExhibitionAudioManager : MonoBehaviour
{
    public static ExhibitionAudioManager Instance;

    private readonly List<AudioSource> registeredExhibitAudios = new List<AudioSource>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void RegisterAudio(AudioSource audioSource)
    {
        if (audioSource == null) return;

        if (!registeredExhibitAudios.Contains(audioSource))
            registeredExhibitAudios.Add(audioSource);
    }

    public void StopAllExhibitAudios()
    {
        foreach (AudioSource audio in registeredExhibitAudios)
        {
            if (audio != null && audio.isPlaying)
                audio.Stop();
        }
    }

    public void PlayExclusive(AudioSource audioToPlay)
    {
        StopAllExhibitAudios();

        if (audioToPlay != null)
            audioToPlay.Play();
    }
}