
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float lifetime = 5f;

    [Header("Wobbly Movement")] // It is made for sin/cos movements
    [SerializeField] private float wobbleAmplitude = 1f;
    [SerializeField] private float wobbleFrequency = 3f;

    private Vector3 startPosition;
    private float elapsedTime = 0f;

    void Start()
    {
        Destroy(gameObject, lifetime);

        startPosition = transform.position;
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;

        // Horizontal movement
        float x = startPosition.x - speed * elapsedTime;

        // Vertical oscillation
        float y = startPosition.y +
                  Mathf.Sin(elapsedTime * wobbleFrequency) * wobbleAmplitude;

        transform.position = new Vector3(x, y, startPosition.z);
    }
}
