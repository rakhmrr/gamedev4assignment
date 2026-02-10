using UnityEngine;

public class CloudGenerator : MonoBehaviour
{
    public GameObject cloudPrefab;    // Префаб облака
    public int cloudCount = 10;       // Количество облаков, которые будут созданы
    public float minCloudSpacing = 5f;  // Минимальное расстояние между облаками
    public float maxCloudSpacing = 7f;  // Максимальное расстояние между облаками
    public float minHeight = 2f;      // Минимальная высота облаков
    public float maxHeight = 5f;      // Максимальная высота облаков
    public float moveSpeed = 2f;      // Скорость облаков по оси X
    public float firstCloudDistance = 5f; // Расстояние между первым и вторым облаком

    private float lastCloudX = 0f;    // Позиция последнего облака по оси X

    void Start()
    {
        GenerateClouds();  // Генерация начальных облаков
    }

    void Update()
    {
        MoveClouds();  // Двигаем облака влево
    }

    // Генерация облаков
    void GenerateClouds()
    {
        // Сгенерируем первое облако с фиксированным расстоянием
        float cloudX = lastCloudX + firstCloudDistance;  // Расстояние между первым и вторым облаком
        float cloudY = Random.Range(minHeight, maxHeight);  // Случайная высота облака
        Instantiate(cloudPrefab, new Vector3(cloudX, cloudY, 0f), Quaternion.identity);
        lastCloudX = cloudX;

        // Генерация остальных облаков с случайным расстоянием
        for (int i = 1; i < cloudCount; i++)
        {
            cloudX = lastCloudX + Random.Range(minCloudSpacing, maxCloudSpacing);  // Генерация случайного расстояния между облаками
            cloudY = Random.Range(minHeight, maxHeight);  // Случайная высота облака

            Instantiate(cloudPrefab, new Vector3(cloudX, cloudY, 0f), Quaternion.identity);  // Генерация облака
            lastCloudX = cloudX;  // Обновляем позицию для следующего облака
        }
    }

    // Движение облаков влево
    void MoveClouds()
    {
        // Получаем все облака с тегом "Cloud"
        GameObject[] clouds = GameObject.FindGameObjectsWithTag("Cloud");

        foreach (GameObject cloud in clouds)
        {
            // Двигаем облака влево
            cloud.transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);

            // Если облако выходит за пределы экрана, удаляем его и генерируем новое справа
            if (cloud.transform.position.x < -10f)  // Если облако ушло за левый край
            {
                Destroy(cloud);  // Удаляем облако
                GenerateClouds();  // Генерируем новое облако справа
            }
        }
    }
}
