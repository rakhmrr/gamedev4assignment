using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SettingsManager : MonoBehaviour
{
    public Slider musicSlider;
    public Slider sfxSlider;
    public Toggle extraToggle;

    private float musicValue;
    private float sfxValue;
    private bool toggleValue;

    private float savedMusic;
    private float savedSFX;
    private bool savedToggle;

    void Start()
    {
        // Загружаем сохранённые значения
        savedMusic = PlayerPrefs.GetFloat("MusicVolume", 1f);
        savedSFX = PlayerPrefs.GetFloat("SFXVolume", 1f);
        savedToggle = PlayerPrefs.GetInt("ExtraToggle", 1) == 1;

        musicSlider.value = savedMusic;
        sfxSlider.value = savedSFX;
        extraToggle.isOn = savedToggle;

        musicValue = savedMusic;
        sfxValue = savedSFX;
        toggleValue = savedToggle;

        musicSlider.onValueChanged.AddListener(OnMusicChange);
        sfxSlider.onValueChanged.AddListener(OnSFXChange);
        extraToggle.onValueChanged.AddListener(OnToggleChange);

        ApplyAudio(savedMusic, savedSFX);
    }

    void OnMusicChange(float value)
    {
        musicValue = value;
        if (AudioManager.instance != null)
            AudioManager.instance.MusicSource.volume = value;
    }

    void OnSFXChange(float value)
    {
        sfxValue = value;
        if (AudioManager.instance != null)
            AudioManager.instance.SFXSource.volume = value;
    }

    void OnToggleChange(bool value)
    {
        toggleValue = value;
    }

    // APPLY — единственное место сохранения
    public void ApplySettings()
    {
        PlayerPrefs.SetFloat("MusicVolume", musicValue);
        PlayerPrefs.SetFloat("SFXVolume", sfxValue);
        PlayerPrefs.SetInt("ExtraToggle", toggleValue ? 1 : 0);
        PlayerPrefs.Save();

        savedMusic = musicValue;
        savedSFX = sfxValue;
        savedToggle = toggleValue;
    }

    // BACK — НЕ сохраняет
    public void BackButton()
    {
        ApplyAudio(savedMusic, savedSFX);
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void ApplyAudio(float music, float sfx)
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.MusicSource.volume = music;
            AudioManager.instance.SFXSource.volume = sfx;
        }
    }
}
