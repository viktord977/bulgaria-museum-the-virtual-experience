using UnityEngine;
using UnityEngine.Events;

public class LanguageManager : MonoBehaviour
{
    public static LanguageManager Instance;

    public enum Language
    {
        English,
        Bulgarian
    }

    private const string LanguageKey = "SelectedLanguage";

    public Language CurrentLanguage { get; private set; } = Language.Bulgarian;

    public UnityEvent OnLanguageChanged = new UnityEvent();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadLanguage();
    }

    public void SetEnglish()
    {
        SetLanguage(Language.English);
    }

    public void SetBulgarian()
    {
        SetLanguage(Language.Bulgarian);
    }

    public void SetLanguage(Language language)
    {
        CurrentLanguage = language;

        PlayerPrefs.SetString(LanguageKey, language.ToString());
        PlayerPrefs.Save();

        OnLanguageChanged.Invoke();
    }

    private void LoadLanguage()
    {
        string savedLanguage = PlayerPrefs.GetString(LanguageKey, Language.Bulgarian.ToString());

        if (System.Enum.TryParse(savedLanguage, out Language loadedLanguage))
        {
            CurrentLanguage = loadedLanguage;
        }
        else
        {
            CurrentLanguage = Language.Bulgarian;
        }
    }
}