using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Applies and persists the player settings: sound, music, screen resolution,
/// mouse sensitivity and language.
/// </summary>
public class SettingsController : MonoBehaviour
{
    public Slider SoundSlider;
    public Slider MusicSlider;
    public Slider SensitivitySlider;
    public Dropdown ResolutionDropdown;
    public Dropdown LanguageDropdown;
    public AudioSource MusicSource;

    private static readonly Vector2Int[] Resolutions =
    {
        new Vector2Int(1920, 1080),
        new Vector2Int(1600, 900),
        new Vector2Int(1280, 720),
        new Vector2Int(2560, 1440),
        new Vector2Int(3840, 2160)
    };

    private void Awake()
    {
        float sound = PlayerPrefs.GetFloat("Settings.Sound", 0.8f);
        float music = PlayerPrefs.GetFloat("Settings.Music", 0.6f);
        float sensitivity = PlayerPrefs.GetFloat("Settings.Sensitivity", 1.5f);
        int resolution = PlayerPrefs.GetInt("Settings.Resolution", 0);
        int language = PlayerPrefs.GetInt("Settings.Language", 0);

        if (SoundSlider != null)
        {
            SoundSlider.SetValueWithoutNotify(sound);
            SoundSlider.onValueChanged.AddListener(SetSound);
        }

        if (MusicSlider != null)
        {
            MusicSlider.SetValueWithoutNotify(music);
            MusicSlider.onValueChanged.AddListener(SetMusic);
        }

        if (SensitivitySlider != null)
        {
            SensitivitySlider.SetValueWithoutNotify(sensitivity);
            SensitivitySlider.onValueChanged.AddListener(SetSensitivity);
        }

        if (ResolutionDropdown != null)
        {
            ResolutionDropdown.SetValueWithoutNotify(Mathf.Clamp(resolution, 0, Resolutions.Length - 1));
            ResolutionDropdown.onValueChanged.AddListener(SetResolution);
        }

        if (LanguageDropdown != null)
        {
            LanguageDropdown.SetValueWithoutNotify(language);
            LanguageDropdown.onValueChanged.AddListener(SetLanguage);
        }

        ApplySound(sound);
        ApplyMusic(music);
        ApplyResolution(resolution);
        Localization.SetLanguage(language, false);
    }

    public void SetSound(float value)
    {
        ApplySound(value);
        PlayerPrefs.SetFloat("Settings.Sound", value);
        PlayerPrefs.Save();
    }

    public void SetMusic(float value)
    {
        ApplyMusic(value);
        PlayerPrefs.SetFloat("Settings.Music", value);
        PlayerPrefs.Save();
    }

    public void SetSensitivity(float value)
    {
        PlayerPrefs.SetFloat("Settings.Sensitivity", value);
        PlayerPrefs.Save();
    }

    public void SetResolution(int index)
    {
        ApplyResolution(index);
        PlayerPrefs.SetInt("Settings.Resolution", index);
        PlayerPrefs.Save();
    }

    public void SetLanguage(int index)
    {
        Localization.SetLanguage(index);
    }

    private void ApplySound(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
    }

    private void ApplyMusic(float value)
    {
        if (MusicSource == null && UiAudio.Instance != null) MusicSource = UiAudio.Instance.MusicSource;
        if (MusicSource != null) MusicSource.volume = Mathf.Clamp01(value);
    }

    private void ApplyResolution(int index)
    {
        if (index < 0 || index >= Resolutions.Length) index = 0;
        var size = Resolutions[index];
        Screen.SetResolution(size.x, size.y, FullScreenMode.FullScreenWindow);
    }
}
