using UnityEngine;
using UnityEngine.UI;  // Для работы с UI

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource MusicSource;    // Источник музыки
    public AudioSource SFXSource;      // Источник звуковых эффектов
    public Slider musicSlider;         // Слайдер для регулировки громкости музыки
    public Slider sfxSlider;           // Слайдер для регулировки громкости SFX
    public Toggle soundToggle;         // Тогл для включения/выключения звуков

    private void Awake()
    {
        // Проверяем, чтобы не было дублирующихся экземпляров AudioManager
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject); // Сохраняем объект при смене сцен

        // Загружаем сохраненную громкость из PlayerPrefs, если она существует
        MusicSource.volume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        SFXSource.volume = PlayerPrefs.GetFloat("SFXVolume", 1f);

        // Устанавливаем громкость на основе слайдеров
        musicSlider.value = MusicSource.volume;
        sfxSlider.value = SFXSource.volume;

        // Устанавливаем обработчики событий для слайдеров и Toggle
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        soundToggle.onValueChanged.AddListener(ToggleSound);
    }

    // Метод для воспроизведения музыки
    public void PlayMusic(AudioClip clip)
    {
        if (MusicSource.clip == clip) return;

        MusicSource.clip = clip;
        MusicSource.loop = true;
        MusicSource.Play();
    }

    // Метод для воспроизведения SFX
    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }

    // Метод для изменения громкости музыки
    public void SetMusicVolume(float volume)
    {
        MusicSource.volume = volume;
        PlayerPrefs.SetFloat("MusicVolume", volume);  // Сохраняем громкость музыки
    }

    // Метод для изменения громкости SFX
    public void SetSFXVolume(float volume)
    {
        SFXSource.volume = volume;
        PlayerPrefs.SetFloat("SFXVolume", volume);  // Сохраняем громкость SFX
    }

    // Метод для включения/выключения звуков
    public void ToggleSound(bool isSoundOn)
    {
        if (isSoundOn)
        {
            // Включаем звук (восстанавливаем громкость)
            MusicSource.volume = PlayerPrefs.GetFloat("MusicVolume", 1f);
            SFXSource.volume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        }
        else
        {
            // Выключаем звук (устанавливаем громкость 0)
            MusicSource.volume = 0f;
            SFXSource.volume = 0f;
        }
    }
}
