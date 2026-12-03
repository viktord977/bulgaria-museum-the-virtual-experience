using UnityEngine;
using UnityEngine.Audio;

public class GameSettings : MonoBehaviour
{
    public static GameSettings Instance;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer mixer;

    // NOTE: The project's AudioMixer (Assets/Sounds/NewAudioMixer.mixer) exposes
    // exactly these parameter names. The defaults below match them. If a scene has
    // stale values (e.g. the old "MusicVol"), SetMixerVolume() falls back to the
    // canonical names so audio still works.
    [Header("Mixer Params")]
    [SerializeField] private string musicParam = "MusicVolume";
    [SerializeField] private string sfxParam = "SFXVolume";
    [SerializeField] private string voiceParam = "VoiceVolume";

    // Canonical exposed parameter names on NewAudioMixer (used as a safety fallback).
    private const string CanonicalMusic = "MusicVolume";
    private const string CanonicalSfx = "SFXVolume";
    private const string CanonicalVoice = "VoiceVolume";

    // PlayerPrefs keys are aligned with AudioSettingsManager so both stay in sync.
    private const string MusicKey = "MusicVolume";
    private const string SfxKey = "SFXVolume";
    private const string VoiceKey = "VoiceVolume";
    private const string LanguageKey = "SelectedLanguage";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadSettings();
    }

    public void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat(MusicKey, value);
        SetMixerVolume(musicParam, CanonicalMusic, value);
        PlayerPrefs.Save();
    }

    public void SetSfxVolume(float value)
    {
        PlayerPrefs.SetFloat(SfxKey, value);
        SetMixerVolume(sfxParam, CanonicalSfx, value);
        PlayerPrefs.Save();
    }

    public void SetVoiceVolume(float value)
    {
        PlayerPrefs.SetFloat(VoiceKey, value);
        SetMixerVolume(voiceParam, CanonicalVoice, value);
        PlayerPrefs.Save();
    }

    public void SetLanguage(string language)
    {
        PlayerPrefs.SetString(LanguageKey, language);
        PlayerPrefs.Save();
    }

    public string GetLanguage()
    {
        return PlayerPrefs.GetString(LanguageKey, "Bulgarian");
    }

    public void LoadSettings()
    {
        float music = PlayerPrefs.GetFloat(MusicKey, 1f);
        float sfx = PlayerPrefs.GetFloat(SfxKey, 1f);
        float voice = PlayerPrefs.GetFloat(VoiceKey, 1f);

        SetMixerVolume(musicParam, CanonicalMusic, music);
        SetMixerVolume(sfxParam, CanonicalSfx, sfx);
        SetMixerVolume(voiceParam, CanonicalVoice, voice);
    }

    private void SetMixerVolume(string paramName, string canonicalParam, float value)
    {
        if (mixer == null) return;

        value = Mathf.Clamp(value, 0.0001f, 1f);
        float db = Mathf.Log10(value) * 20f;

        // Hub's serialized names are the stale "MusicVol/SfxVol/VoiceVol", and SetFloat on a
        // name that isn't exposed logs a Console error every load. Use the mixer's real
        // exposed name (same as AudioSettingsManager) whenever one is known.
        string target = string.IsNullOrEmpty(canonicalParam) ? paramName : canonicalParam;
        mixer.SetFloat(target, db);
    }
}