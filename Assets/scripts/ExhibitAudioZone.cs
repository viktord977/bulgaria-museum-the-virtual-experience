using UnityEngine;

public class ExhibitionAudioTrigger : MonoBehaviour
{
    [Header("Audio Sources for this Exhibit")]
    [SerializeField] private AudioSource[] exhibitAudios;

    [Header("Player Tag")]
    [SerializeField] private string playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        PlayExhibitAudio();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        StopExhibitAudio();
    }

    void PlayExhibitAudio()
    {
        foreach (AudioSource audio in exhibitAudios)
        {
            if (audio != null && !audio.isPlaying)
            {
                audio.Play();
            }
        }
    }

    void StopExhibitAudio()
    {
        foreach (AudioSource audio in exhibitAudios)
        {
            if (audio != null && audio.isPlaying)
            {
                audio.Stop();
            }
        }
    }
}