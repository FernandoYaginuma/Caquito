using UnityEngine;

public class EnemyHitbox : MonoBehaviour
{
    private EnemyController enemy;

    private void Awake()
    {
        enemy = GetComponentInParent<EnemyController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (enemy == null) return;

        if (other.CompareTag("Spike"))
        {
            enemy.Die();
        }
    }
}
