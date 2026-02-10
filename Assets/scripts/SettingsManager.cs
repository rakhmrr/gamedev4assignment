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
        // Загружаем сохраненные значения
        savedMusic = PlayerPrefs.GetFloat("MusicVolume", 1f);
        savedSFX = PlayerPrefs.GetFloat("SFXVolume", 1f);
        savedToggle = PlayerPrefs.GetInt("ExtraToggle", 1) == 1;

        // Устанавливаем начальные значения слайдеров и Toggle
        musicSlider.value = savedMusic;
        sfxSlider.value = savedSFX;
        extraToggle.isOn = savedToggle;

        musicValue = savedMusic;
        sfxValue = savedSFX;
        toggleValue = savedToggle;

        // Добавляем слушатели для изменений слайдеров и Toggle
        musicSlider.onValueChanged.AddListener(OnMusicChange);
        sfxSlider.onValueChanged.AddListener(OnSFXChange);
        extraToggle.onValueChanged.AddListener(OnToggleChange);

        // Применяем сохраненные настройки звука
        ApplyAudio(savedMusic, savedSFX);
    }

    // Изменение громкости музыки
    void OnMusicChange(float value)
    {
        musicValue = value;
        if (AudioManager.instance != null)
            AudioManager.instance.MusicSource.volume = value;
    }

    // Изменение громкости звуковых эффектов
    void OnSFXChange(float value)
    {
        sfxValue = value;
        if (AudioManager.instance != null)
            AudioManager.instance.SFXSource.volume = value;
    }

    // Изменение состояния Toggle
    void OnToggleChange(bool value)
    {
        toggleValue = value;
    }

    // Применение настроек
    public void ApplySettings()
    {
        // Сохраняем настройки в PlayerPrefs
        PlayerPrefs.SetFloat("MusicVolume", musicValue);
        PlayerPrefs.SetFloat("SFXVolume", sfxValue);
        PlayerPrefs.SetInt("ExtraToggle", toggleValue ? 1 : 0);
        PlayerPrefs.Save();

        // Обновляем локальные сохраненные значения
        savedMusic = musicValue;
        savedSFX = sfxValue;
        savedToggle = toggleValue;

        // Применяем изменения громкости
        ApplyAudio(savedMusic, savedSFX);
    }

    // Кнопка "Назад" — возвращение в главное меню
    public void BackButton()
    {
        ApplyAudio(savedMusic, savedSFX);  // Применяем громкость перед возвратом
        Time.timeScale = 1f;  // Восстанавливаем нормальное время игры
        SceneManager.LoadScene("MainMenu");  // Загружаем главное меню
    }

    // Применение громкости музыки и SFX
    void ApplyAudio(float music, float sfx)
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.MusicSource.volume = music;
            AudioManager.instance.SFXSource.volume = sfx;
        }
    }
}
