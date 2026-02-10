using UnityEngine;

public class CatCollision : MonoBehaviour
{
    private CatMovement catMovement;  // Ссылка на скрипт CatMovement

    void Start()
    {
        // Получаем ссылку на компонент CatMovement
        catMovement = GetComponent<CatMovement>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Если кошка столкнулась с объектом, который вызывает конец игры
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            catMovement.TriggerGameOver();  // Вызов метода для завершения игры
        }
    }
}
