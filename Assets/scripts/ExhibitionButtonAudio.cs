using UnityEngine;

public class ExhibitionButtonAudio : MonoBehaviour
{
    [SerializeField] private AudioSource detailedAudio;

    private void Start()
    {
        if (detailedAudio != null && ExhibitionAudioManager.Instance != null)
        {
            ExhibitionAudioManager.Instance.RegisterAudio(detailedAudio);
        }
    }

    public void PlayDetailedAudio()
    {
        if (detailedAudio == null) return;

        ExhibitionAudioManager.Instance?.PlayExclusive(detailedAudio);
    }
}