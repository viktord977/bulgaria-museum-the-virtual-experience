using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Shows the interface in Bulgarian or English. Scenes keep their English texts;
/// texts and lettered buttons get a localizing component when a scene loads.
/// </summary>
public static class UiLocalizer
{
    private const string LanguageKey = "SelectedLanguage";

    private static readonly Dictionary<string, string> Bulgarian = new Dictionary<string, string>
    {
        { "BULGARIAN MUSEUM VR", "БЪЛГАРСКИ МУЗЕЙ VR" },
        { "Back", "Назад" },
        { "Music", "Музика" },
        { "SFX", "Ефекти" },
        { "AI Sound", "Глас (ИИ)" },
        { "AI Voice", "Глас (ИИ)" },
        { "Loading", "Зареждане" },
        { "Loading.", "Зареждане." },
        { "Loading..", "Зареждане.." },
        { "Loading...", "Зареждане..." },
        { "Are you sure?", "Сигурни ли сте?" },
        { "Exit", "Изход" },
        { "Lift", "Повдигни" },
        { "Console", "Конзола" },
        { "Hub", "Хъб" },
        { "HUB", "ХЪБ" },
        { "Bulgarian", "Български" },
        { "Hall I", "Зала I" },
        { "Hall II", "Зала II" },
        { "Hall III", "Зала III" },
        { "HALL I Shipka", "ЗАЛА I\nШипка" },
        { "HALL II Panagyurishte Treasure", "ЗАЛА II\nПанагюрско съкровище" },
        { "HALL III Bulgaria during WW2", "ЗАЛА III\nВтората\nсветовна война" },
        { "Shipka Monument (Modern View)", "Паметникът на Шипка (съвременен изглед)" },
        { "Aerial View of Shipka Pass and Monument", "Изглед от въздуха към прохода Шипка и паметника" },
        { "Historic Engraving of Shipka Pass", "Историческа гравюра на Шипченския проход" },
        { "The Defence of Shipka Peak", "Отбраната на връх Шипка" },
        { "The Discovery of the Panagyurishte Treasure", "Откриването на Панагюрското съкровище" },
        { "Thracian Gold Craftsmanship and Royal Rituals", "Тракийско златарство и царски ритуали" },
        { "Bulgaria Enters World War II", "България влиза във Втората световна война" },
        { "The Rescue of Bulgarian Jews", "Спасяването на българските евреи" },
        { "The Bulgarian Army During the War", "Българската армия по време на войната" },
        { "Bulgaria Changes Sides in 1944", "България сменя страната си през 1944 г." },
    };

    public static bool IsBulgarian
    {
        get
        {
            if (LanguageManager.Instance != null)
                return LanguageManager.Instance.CurrentLanguage == LanguageManager.Language.Bulgarian;

            return PlayerPrefs.GetString(LanguageKey, "Bulgarian") == "Bulgarian";
        }
    }

    /// <summary>Returns the text in the selected language; unknown texts are returned unchanged.</summary>
    public static string Translate(string english)
    {
        if (!IsBulgarian || string.IsNullOrEmpty(english)) return english;

        string key = Regex.Replace(english, @"\s+", " ").Trim();
        return Bulgarian.TryGetValue(key, out string translated) ? translated : english;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Searches everything, because the pause menu moves itself out of its scene.
        foreach (TMP_Text text in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            AddTo<LocalizedText>(text);

        foreach (Image image in Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            AddTo<LocalizedImage>(image);
    }

    /// <summary>Localizes the texts of an object that was created while the program runs.</summary>
    public static void Attach(GameObject root)
    {
        foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
            AddTo<LocalizedText>(text);
    }

    private static void AddTo<T>(Component target) where T : Component
    {
        if (target.GetComponent<T>() == null)
            target.gameObject.AddComponent<T>();
    }
}
