using UnityEngine;

[System.Serializable]
public class LocalizedAudio
{
    public AudioClip english;
    public AudioClip bulgarian;

    public AudioClip GetClip()
    {
        // LanguageManager lives in MainMenu; fall back to English when a scene is played directly.
        if (LanguageManager.Instance != null &&
            LanguageManager.Instance.CurrentLanguage == LanguageManager.Language.Bulgarian &&
            bulgarian != null)
            return bulgarian;

        return english;
    }
}
