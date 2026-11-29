using System.Collections;
using UnityEngine;

public class ExhibitionAudio : MonoBehaviour
{
    public AudioSource audioSource;

    [Header("Audio")]
    public LocalizedAudio introAudio;
    public LocalizedAudio fullAudio;

    [Header("Pause Fade")]
    [SerializeField] private float pauseFadeDuration = 0.4f;

    private enum AudioState
    {
        None,
        Intro,
        Full
    }

    // The one exhibit narration allowed to play at a time, across every exhibit in the scene.
    private static ExhibitionAudio current;
    private static bool narrationPaused = false;

    private AudioState currentState = AudioState.None;
    private float baseVolume = 1f;
    private Coroutine fadeRoutine;

    // Statics survive between Play sessions when domain reload is disabled, so clear them.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        current = null;
        narrationPaused = false;
    }

    private void Awake()
    {
        if (audioSource != null)
            baseVolume = audioSource.volume;
    }

    private void OnEnable()
    {
        if (LanguageManager.Instance != null)
            LanguageManager.Instance.OnLanguageChanged.AddListener(OnLanguageChanged);
    }

    private void OnDisable()
    {
        if (LanguageManager.Instance != null)
            LanguageManager.Instance.OnLanguageChanged.RemoveListener(OnLanguageChanged);

        StopAllAudio();
    }

    private void OnDestroy()
    {
        if (current == this)
            current = null;
    }

    public void PlayIntro()
    {
        PlayClip(introAudio, AudioState.Intro);
    }

    public void PlayFull()
    {
        PlayClip(fullAudio, AudioState.Full);
    }

    private void PlayClip(LocalizedAudio localized, AudioState state)
    {
        if (narrationPaused) return;

        if (audioSource == null)
        {
            Debug.LogWarning($"{name}: ExhibitionAudio has no AudioSource assigned.", this);
            return;
        }

        AudioClip clip = localized != null ? localized.GetClip() : null;

        if (clip == null)
        {
            Debug.LogWarning($"{name}: ExhibitionAudio has no {state} clip for the current language.", this);
            return;
        }

        // Stop whichever exhibit (this one or another) is currently narrating.
        if (current != null && current != this)
            current.StopAllAudio();

        StopAllAudio();

        audioSource.volume = baseVolume;
        audioSource.clip = clip;
        audioSource.Play();

        currentState = state;
        current = this;
    }

    public void StopAllAudio()
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
            fadeRoutine = null;
        }

        if (audioSource != null)
        {
            audioSource.Stop();
            audioSource.volume = baseVolume;
        }

        currentState = AudioState.None;

        if (current == this)
            current = null;
    }

    // Called by PauseSystem. Fades the active narration out and pauses it; music is not touched.
    public static void PauseNarration()
    {
        narrationPaused = true;

        if (current != null && current.isActiveAndEnabled)
            current.StartFade(0f, true);
    }

    // Called by PauseSystem. Resumes the paused narration and fades it back in.
    public static void ResumeNarration()
    {
        narrationPaused = false;

        if (current != null && current.isActiveAndEnabled && current.currentState != AudioState.None)
        {
            current.audioSource.UnPause();
            current.StartFade(current.baseVolume, false);
        }
    }

    private void StartFade(float targetVolume, bool pauseAtEnd)
    {
        if (audioSource == null) return;

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeRoutine(targetVolume, pauseAtEnd));
    }

    private IEnumerator FadeRoutine(float targetVolume, bool pauseAtEnd)
    {
        float startVolume = audioSource.volume;
        float elapsed = 0f;

        // Unscaled time so the fade still runs if timeScale is ever set to 0.
        while (elapsed < pauseFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsed / pauseFadeDuration);
            yield return null;
        }

        audioSource.volume = targetVolume;

        if (pauseAtEnd)
            audioSource.Pause();

        fadeRoutine = null;
    }

    private void OnLanguageChanged()
    {
        if (audioSource == null || !audioSource.isPlaying) return;

        if (currentState == AudioState.Intro)
        {
            PlayIntro();
        }
        else if (currentState == AudioState.Full)
        {
            PlayFull();
        }
    }
}
