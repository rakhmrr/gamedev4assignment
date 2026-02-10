using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    public GameObject platformPrefab;   // Платформа префаб
    public int initialPlatforms = 5;    // Сколько стартовых платформ
    public float levelWidth = 3f;       // Ширина, в пределах которой платформа может появиться
    public float minY = 1f;             // Минимальный вертикальный отступ
    public float maxY = 3f;             // Максимальный вертикальный отступ

    private float lastY;                // Высота последней платформы

    void Start()
    {
        // Создаём стартовые платформы
        for (int i = 0; i < initialPlatforms; i++)
        {
            SpawnPlatform(i * 2f); // равномерно вверх
        }
    }

    public void SpawnPlatform(float yPos)
    {
        float xPos = Random.Range(-levelWidth, levelWidth);
        Vector3 spawnPos = new Vector3(xPos, yPos, 0f);
        Instantiate(platformPrefab, spawnPos, Quaternion.identity);
        lastY = yPos;
    }

    void Update()
    {
        // Генерируем новые платформы выше, когда кошка поднимается
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && player.transform.position.y > lastY - 5f)
        {
            float nextY = lastY + Random.Range(minY, maxY);
            SpawnPlatform(nextY);
        }
    }
}
