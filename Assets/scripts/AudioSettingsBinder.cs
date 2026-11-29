using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsBinder : MonoBehaviour
{
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider musicSlider;

    private void Start()
    {
        var s = AudioSettings.Instance;
        if (!s) { Debug.LogWarning("AudioSettings missing in scene."); return; }

        if (sfxSlider)
        {
            sfxSlider.SetValueWithoutNotify(s.GetSfx());
            sfxSlider.onValueChanged.AddListener(s.SetSfx);
        }

        if (musicSlider)
        {
            musicSlider.SetValueWithoutNotify(s.GetMusic());
            musicSlider.onValueChanged.AddListener(s.SetMusic);
        }
    }
}
