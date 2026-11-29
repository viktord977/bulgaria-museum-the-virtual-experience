using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class PauseMenuInit : MonoBehaviour
{
    [Header("Mixer")]
    public AudioMixer mixer;
    public string musicParam = "MusicVol";
    public string sfxParam = "SfxVol";
    public string voiceParam = "VoiceVol";

    [Header("Sliders")]
    public Slider musicSlider;
    public Slider sfxSlider;
    public Slider voiceSlider;

    const string PrefMusic = "vol_music";
    const string PrefSfx = "vol_sfx";
    const string PrefVoice = "vol_voice";

    void Start()
    {
        // Load saved values or default to 1
        float m = PlayerPrefs.GetFloat(PrefMusic, 1f);
        float s = PlayerPrefs.GetFloat(PrefSfx, 1f);
        float v = PlayerPrefs.GetFloat(PrefVoice, 1f);

        // Set slider UI WITHOUT triggering events
        SetSliderValue(musicSlider, m);
        SetSliderValue(sfxSlider, s);
        SetSliderValue(voiceSlider, v);

        // Apply to mixer immediately so audio matches sliders
        SetMixer(musicParam, m);
        SetMixer(sfxParam, s);
        SetMixer(voiceParam, v);
    }

    void SetSliderValue(Slider slider, float value)
    {
        if (!slider) return;
        slider.SetValueWithoutNotify(Mathf.Clamp01(value));
    }

    void SetMixer(string param, float linear01)
    {
        if (!mixer) return;

        linear01 = Mathf.Clamp(linear01, 0.0001f, 1f);
        float db = Mathf.Log10(linear01) * 20f;
        mixer.SetFloat(param, db);
    }
}