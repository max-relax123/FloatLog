using UnityEngine;

public class FloatingLog : MonoBehaviour
{
    [Header("Настройки покачивания")]
    [SerializeField] private float maxAngle = 10f;
    [SerializeField] private float waveSpeed = 2f;

    private Quaternion initialRotation;
    private int currentCorner = -1;
    private float timer = 0f;

    private readonly Vector2[] cornerDirections = new Vector2[]
    {
        new Vector2( 1f,  1f),
        new Vector2( 1f, -1f),
        new Vector2(-1f,  1f),
        new Vector2(-1f, -1f)
    };

    private void Start()
    {
        initialRotation = transform.rotation;
        PickNextCorner();
    }

    private void Update()
    {
        timer += Time.deltaTime * waveSpeed;

        if (timer >= Mathf.PI)
        {
            timer = 0f;
            PickNextCorner();
        }

        float wave = Mathf.Sin(timer);

        Vector2 dir = cornerDirections[currentCorner];
        float angleX = dir.x * maxAngle * wave;
        float angleZ = dir.y * maxAngle * wave;

        transform.rotation = initialRotation * Quaternion.Euler(angleX, 0f, angleZ);
    }

    private void PickNextCorner()
    {
        int nextCorner;
        do
        {
            nextCorner = Random.Range(0, 4);
        }
        while (nextCorner == currentCorner);

        currentCorner = nextCorner;
    }
}
