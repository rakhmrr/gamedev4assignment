using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject settingsPanel;
    public GameObject hudPanel;

    [Header("HUD")]
    public Text scoreText;

    [Header("Game Over")]
    public Text finalScoreText;

    [Header("Settings UI")]
    public Slider musicSlider;
    public Slider sfxSlider;
    public Toggle extraToggle;

    // temp values (live preview)
    private float musicValue;
    private float sfxValue;
    private bool toggleValue;

    // saved values (for cancel/back)
    private float savedMusic;
    private float savedSFX;
    private bool savedToggle;

    private bool isPaused = false;

    void Start()
    {
        // Panels state
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        settingsPanel.SetActive(false);
        hudPanel.SetActive(true);

        Time.timeScale = 1f;

        LoadSettings();

        // UI listeners
        musicSlider.onValueChanged.AddListener(OnMusicChanged);
        sfxSlider.onValueChanged.AddListener(OnSFXChanged);
        extraToggle.onValueChanged.AddListener(OnToggleChanged);
    }

    void Update()
    {
        // ESC Pause
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    // ================= SETTINGS =================

    void LoadSettings()
    {
        savedMusic = PlayerPrefs.GetFloat("MusicVolume", 1f);
        savedSFX = PlayerPrefs.GetFloat("SFXVolume", 1f);
        savedToggle = PlayerPrefs.GetInt("ExtraToggle", 1) == 1;

        ResetSettingsToSaved();
        ApplyAudio(savedMusic, savedSFX);
    }

    void ApplyAudio(float music, float sfx)
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.MusicSource.volume = music;
            AudioManager.instance.SFXSource.volume = sfx;
        }
    }

    void ResetSettingsToSaved()
    {
        // Восстановить временные значения из сохранённых
        musicValue = savedMusic;
        sfxValue = savedSFX;
        toggleValue = savedToggle;

        // Обновить UI
        musicSlider.value = savedMusic;
        sfxSlider.value = savedSFX;
        extraToggle.isOn = savedToggle;
    }

    public void OnMusicChanged(float value)
    {
        musicValue = value;
        if (AudioManager.instance != null)
            AudioManager.instance.MusicSource.volume = value;
    }

    public void OnSFXChanged(float value)
    {
        sfxValue = value;
        if (AudioManager.instance != null)
            AudioManager.instance.SFXSource.volume = value;
    }

    public void OnToggleChanged(bool value)
    {
        toggleValue = value;
        // placeholder gameplay option
    }

    public void ApplySettings()
    {
        // Сохраняем изменения
        PlayerPrefs.SetFloat("MusicVolume", musicValue);
        PlayerPrefs.SetFloat("SFXVolume", sfxValue);
        PlayerPrefs.SetInt("ExtraToggle", toggleValue ? 1 : 0);
        PlayerPrefs.Save();

        // Обновляем сохранённые значения
        savedMusic = musicValue;
        savedSFX = sfxValue;
        savedToggle = toggleValue;
    }

    public void OpenSettingsPanel()
    {
        ResetSettingsToSaved();

        settingsPanel.SetActive(true);
        pausePanel.SetActive(false);
    }

    public void CloseSettingsPanel()
    {
        // rollback if not applied
        ResetSettingsToSaved();
        ApplyAudio(savedMusic, savedSFX);

        settingsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    // ================= PAUSE =================

    public void PauseGame()
    {
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        hudPanel.SetActive(false);
        isPaused = true;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
        hudPanel.SetActive(true);
        isPaused = false;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    // ================= GAME OVER =================

    public void UpdateScore(int score)
    {
        scoreText.text = "Score: " + score;
    }

    public void TriggerGameOver(int score)
    {
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
        hudPanel.SetActive(false);
        finalScoreText.text = "Score: " + score;
    }
}
