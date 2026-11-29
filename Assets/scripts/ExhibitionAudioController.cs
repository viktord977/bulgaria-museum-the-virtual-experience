using UnityEngine;

public class ExhibitionAudioController : MonoBehaviour
{
    [Header("English Audio")]
    [SerializeField] private AudioSource introAudioEnglish;
    [SerializeField] private AudioSource detailedAudioEnglish;

    [Header("Bulgarian Audio")]
    [SerializeField] private AudioSource introAudioBulgarian;
    [SerializeField] private AudioSource detailedAudioBulgarian;

    [Header("Player Tag")]
    [SerializeField] private string playerTag = "Player";

    private bool playerInside = false;
    private bool detailedAudioIsActive = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        playerInside = true;
        detailedAudioIsActive = false;

        PlayIntroAudio();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        playerInside = false;
        detailedAudioIsActive = false;

        StopAllAudio();
    }

    public void PlayIntroAudio()
    {
        StopAllAudio();

        AudioSource selectedIntro = GetIntroAudio();

        if (selectedIntro != null)
            selectedIntro.Play();
    }

    public void PlayDetailedAudio()
    {
        if (!playerInside) return;

        StopAllAudio();

        detailedAudioIsActive = true;

        AudioSource selectedDetailed = GetDetailedAudio();

        if (selectedDetailed != null)
            selectedDetailed.Play();
    }

    public void StopAllAudio()
    {
        StopAudio(introAudioEnglish);
        StopAudio(detailedAudioEnglish);
        StopAudio(introAudioBulgarian);
        StopAudio(detailedAudioBulgarian);
    }

    private void StopAudio(AudioSource audio)
    {
        if (audio != null && audio.isPlaying)
            audio.Stop();
    }

    private AudioSource GetIntroAudio()
    {
        if (LanguageManager.Instance != null &&
            LanguageManager.Instance.CurrentLanguage == LanguageManager.Language.Bulgarian)
        {
            return introAudioBulgarian;
        }

        return introAudioEnglish;
    }

    private AudioSource GetDetailedAudio()
    {
        if (LanguageManager.Instance != null &&
            LanguageManager.Instance.CurrentLanguage == LanguageManager.Language.Bulgarian)
        {
            return detailedAudioBulgarian;
        }

        return detailedAudioEnglish;
    }
}