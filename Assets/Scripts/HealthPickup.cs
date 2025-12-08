using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [Header("Configuração")]
    [SerializeField] private int healAmount = 20;

    [Header("Efeito visual")]
    [SerializeField] private float floatAmplitude = 0.25f; 
    [SerializeField] private float floatFrequency = 1.5f;  
    [SerializeField] private float rotateSpeed = 50f;     

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        float newY = startPosition.y + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.Heal(healAmount);
        }

        Destroy(gameObject);
    }
}
