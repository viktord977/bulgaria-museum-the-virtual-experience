using UnityEngine;

public class AudioSettings : MonoBehaviour
{
    public static AudioSettings Instance { get; private set; }

    [Header("Volumes (0..1)")]
    [Range(0f, 1f)] public float SfxVolume = 1f;
    [Range(0f, 1f)] public float MusicVolume = 0.6f;

    [Header("References")]
    [SerializeField] private AudioSource musicSource; // drag your Music AudioSource here

    private const string K_Sfx = "vol_sfx";
    private const string K_Music = "vol_music";

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        Load();
        ApplyMusic();
    }

    public void SetSfx(float v)
    {
        SfxVolume = Mathf.Clamp01(v);
        PlayerPrefs.SetFloat(K_Sfx, SfxVolume);
        PlayerPrefs.Save();
    }

    public void SetMusic(float v)
    {
        MusicVolume = Mathf.Clamp01(v);
        PlayerPrefs.SetFloat(K_Music, MusicVolume);
        PlayerPrefs.Save();
        ApplyMusic();
    }

    public float GetSfx() => SfxVolume;
    public float GetMusic() => MusicVolume;

    public void SetMusicSource(AudioSource src)
    {
        musicSource = src;
        ApplyMusic();
    }

    private void ApplyMusic()
    {
        if (musicSource) musicSource.volume = MusicVolume;
    }

    private void Load()
    {
        SfxVolume = PlayerPrefs.GetFloat(K_Sfx, 1f);
        MusicVolume = PlayerPrefs.GetFloat(K_Music, 0.6f);
    }
}
