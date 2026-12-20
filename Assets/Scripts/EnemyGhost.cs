using UnityEngine;

public class EnemyGhost : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float distance = 3f;
    [SerializeField] private float waveHeight = 0.5f;
    [SerializeField] private float waveSpeed = 2f;
    private Vector3 startPosition;

    [SerializeField] private int damage = 10;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        float x = Mathf.Sin(Time.time * speed) * distance;
        float y = Mathf.Cos(Time.time * waveSpeed) * waveHeight;
        transform.position = startPosition + new Vector3(x, y, 0);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player1") && !other.CompareTag("Player2")) return;

        Inventory inventory = other.GetComponent<Inventory>();

        if (inventory != null && inventory.HasItem("Flashlight"))
        {
            Debug.Log("Player is protected!");
            return;
        }
        HealthSys health = other.GetComponent<HealthSys>();
        if (health != null)
        {
            health.TakeDamage(damage);
            Debug.Log("damage taken");
            
        }
    }
}
