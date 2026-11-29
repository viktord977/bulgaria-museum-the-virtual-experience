using UnityEngine;

public class ExhibitNarrationPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource narrationSource;

    [Tooltip("Optional override clip. If empty, AudioSource clip will be used.")]
    [SerializeField] private AudioClip narrationClip;

    [Header("Behavior")]
    [SerializeField] private bool stopIfAlreadyPlaying = true;
    [SerializeField] private bool restartIfClickedAgain = true;

    public void PlayNarration()
    {
        if (narrationSource == null)
        {
            Debug.LogWarning("No AudioSource assigned.");
            return;
        }

        if (narrationClip != null)
            narrationSource.clip = narrationClip;

        if (narrationSource.isPlaying)
        {
            if (stopIfAlreadyPlaying && restartIfClickedAgain)
            {
                narrationSource.Stop();
                narrationSource.Play();
            }
            else if (stopIfAlreadyPlaying)
            {
                narrationSource.Stop();
            }

            return;
        }

        narrationSource.Play();
    }

    public void StopNarration()
    {
        if (narrationSource != null && narrationSource.isPlaying)
            narrationSource.Stop();
    }
}