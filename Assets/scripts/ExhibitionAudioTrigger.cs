using UnityEngine;

public class ExhibitionAudioTriger : MonoBehaviour
{
    [Header("Auto-play on enter")]
    [SerializeField] private AudioSource introAudio;

    [Header("Other exhibit audios to stop")]
    [SerializeField] private AudioSource[] otherExhibitAudios;

    [Header("Player Tag")]
    [SerializeField] private string playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (introAudio == null) return;

        StopAllExhibitAudios();
        introAudio.Play();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        StopAllExhibitAudios();
    }

    public void StopAllExhibitAudios()
    {
        if (introAudio != null && introAudio.isPlaying)
            introAudio.Stop();

        foreach (AudioSource audio in otherExhibitAudios)
        {
            if (audio != null && audio.isPlaying)
                audio.Stop();
        }
    }
}