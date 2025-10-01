using UnityEngine;

public class Spike : MonoBehaviour
{
    public float lifetime = 5f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // aqui pode aplicar dano se o alvo tiver script de vida
        Destroy(gameObject);
    }
}
