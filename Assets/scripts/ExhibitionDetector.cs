using UnityEngine;

public class ExhibitionDetector : MonoBehaviour
{
    [SerializeField] private ExhibitionAudio exhibitionAudio;
    [SerializeField] private string playerTag = "Player";

    private void Awake()
    {
        if (exhibitionAudio == null)
            exhibitionAudio = GetComponent<ExhibitionAudio>();

        if (exhibitionAudio == null)
            Debug.LogWarning($"{name}: ExhibitionDetector has no ExhibitionAudio assigned.", this);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (exhibitionAudio == null) return;

        exhibitionAudio.PlayIntro();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (exhibitionAudio == null) return;

        // Only stops this exhibit's narration; a zone the player just entered keeps playing.
        exhibitionAudio.StopAllAudio();
    }

    public void PlayFullAudio()
    {
        if (exhibitionAudio == null) return;

        exhibitionAudio.PlayFull();
    }
}
