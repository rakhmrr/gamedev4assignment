using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameStateManager : MonoBehaviour
{
    public GameObject gameOverPanel;  // Панель Game Over
    public Text scoreText;            // Текст для отображения счета

    private int score = 0;            // Счет

    void Start()
    {
        gameOverPanel.SetActive(false);  // Скрываем панель Game Over при старте
    }

    // Вызываем, когда наступает Game Over
    public void GameOver()
    {
        gameOverPanel.SetActive(true);  // Показываем панель Game Over
        scoreText.text = "Score: " + score; // Отображаем результат
        Time.timeScale = 0f; // Останавливаем игру
    }

    // Перезагрузка уровня (при нажатии на Restart)
    public void RestartGame()
    {
        Time.timeScale = 1f; // Возвращаем нормальное время
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Перезагружаем текущую сцену
    }

    // Выход в главное меню (при нажатии на Exit)
    public void ExitGame()
    {
        Time.timeScale = 1f; // Возвращаем нормальное время
        SceneManager.LoadScene("MainMenu"); // Загружаем главное меню
    }

    // Метод для добавления очков
    public void AddScore(int points)
    {
        score += points;
        scoreText.text = "Score: " + score; // Обновляем счет
    }
}
