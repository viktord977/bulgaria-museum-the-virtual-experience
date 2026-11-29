using UnityEngine;

public class LanguageSettingsButton : MonoBehaviour
{
    public void SetEnglish()
    {
        if (LanguageManager.Instance != null)
            LanguageManager.Instance.SetEnglish();
    }

    public void SetBulgarian()
    {
        if (LanguageManager.Instance != null)
            LanguageManager.Instance.SetBulgarian();
    }
}