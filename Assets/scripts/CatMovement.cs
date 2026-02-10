using UnityEngine;
using UnityEngine.UI;  // Для использования UI элементов

public class CatMovement : MonoBehaviour
{
    public float jumpForce = 10f;   // Сила прыжка (можно регулировать в инспекторе)
    public float moveSpeed = 5f;    // Скорость движения по горизонтали (можно регулировать в инспекторе)
    public int scorePerJump = 100;  // Очки за каждый прыжок (можно регулировать в инспекторе)
    public Text scoreText;          // Для отображения счета
    public GameObject gameOverScreen; // Экран Game Over
    public AudioClip jumpSound;     // Звук прыжка

    private Rigidbody2D rb;         // Ссылка на компонент Rigidbody2D кошки
    private bool isGrounded;        // Проверка, на облаке ли кошка
    private int score = 0;          // Счет кошки
    private float moveDirection = 0f;  // Направление движения по оси X (влево или вправо)

    private GameObject currentCloud;  // Текущая платформа (облако)
    private AudioSource audioSource;  // Компонент AudioSource для воспроизведения звуков

    // Добавим ссылку на слайдер громкости музыки и SFX
    public Slider musicSlider;   // Слайдер для управления громкостью музыки
    public Slider sfxSlider;     // Слайдер для управления громкостью SFX (звуков)

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();  // Получаем компонент Rigidbody2D
        audioSource = GetComponent<AudioSource>();  // Получаем компонент AudioSource
        UpdateScore();  // Обновляем счет на UI
        gameOverScreen.SetActive(false);  // Экран Game Over скрыт по умолчанию

        // Устанавливаем громкость игры и SFX
        AudioListener.volume = musicSlider.value;  // Громкость музыки
        audioSource.volume = sfxSlider.value;  // Громкость SFX

        // Привязываем слайдеры к методам изменения громкости
        musicSlider.onValueChanged.AddListener(AdjustMusicVolume);
        sfxSlider.onValueChanged.AddListener(AdjustSFXVolume);
    }

    void Update()
    {
        HandleMovement();  // Управление движением по оси X
        Jump();  // Обработка прыжка

        // Проверка на падение
        if (transform.position.y < -10f)  // Если кошка падает ниже экрана
        {
            TriggerGameOver();
        }
    }

    // Метод для прыжка
    void Jump()
    {
        if (isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);  // Применяем силу для прыжка
            isGrounded = false;  // Кошка больше не на земле

            // Воспроизводим звук прыжка
            audioSource.PlayOneShot(jumpSound);  // Воспроизводим звук прыжка

            // Увеличиваем счет за прыжок
            score += scorePerJump;
            UpdateScore();  // Обновляем счет на UI
        }
    }

    // Обработка ввода для изменения направления прыжка
    void HandleMovement()
    {
        if (Input.GetKey(KeyCode.A)) // Кнопка A
        {
            moveDirection = -1f;  // Влево
        }
        else if (Input.GetKey(KeyCode.D)) // Кнопка D
        {
            moveDirection = 1f;  // Вправо
        }
        else
        {
            moveDirection = 0f;  // Без движения
        }

        rb.linearVelocity = new Vector2(moveDirection * moveSpeed, rb.linearVelocity.y);  // Поддерживаем вертикальную скорость
    }

    // Обработка столкновений
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Cloud")) // Если кошка приземляется на облако
        {
            isGrounded = true;  // Кошка теперь на облаке
            currentCloud = collision.gameObject;  // Сохраняем ссылку на текущее облако

            // Если облако движется влево или вправо, добавляем к скорости кошки
            float cloudSpeed = currentCloud.GetComponent<CloudMovement>().moveSpeed;
            rb.linearVelocity = new Vector2(cloudSpeed, 0f);  // Обновляем скорость кошки в зависимости от скорости облака
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);  // Останавливаем вертикальную скорость
        }

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            TriggerGameOver();
        }
    }

    // Обновление UI для отображения счета
    void UpdateScore()
    {
        scoreText.text = "Score: " + score.ToString();  // Обновляем текст UI с текущим счетом
    }

    // Метод для завершения игры
    public void TriggerGameOver()
    {
        gameOverScreen.SetActive(true);  // Показываем экран Game Over
        Time.timeScale = 0f;  // Останавливаем игру
    }

    // Сброс флага isGrounded, если кошка выходит из коллизии с землей или облаком
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Cloud"))
        {
            isGrounded = false;
        }
    }

    // Метод для изменения громкости музыки
    void AdjustMusicVolume(float volume)
    {
        AudioListener.volume = volume;  // Устанавливаем громкость игры
    }

    // Метод для изменения громкости SFX
    void AdjustSFXVolume(float volume)
    {
        audioSource.volume = volume;  // Устанавливаем громкость для звука прыжка
    }
}
