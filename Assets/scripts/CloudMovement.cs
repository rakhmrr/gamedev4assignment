using UnityEngine;

public class CloudMovement : MonoBehaviour
{
    public float moveSpeed = 2f;  // Скорость облаков по оси X (влево/вправо)

    void Update()
    {
        // Двигаем облака влево
        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
    }
}
