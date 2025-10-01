using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class EnemyController : MonoBehaviour
{
    [Header("Movimento")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float stoppingDistance = 1.5f;

    [Header("Ataque")]
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float attackRange = 1.7f;          // alcance real do golpe
    [SerializeField] private LayerMask playerLayer = ~0;         // defina para a layer do Player se tiver

    [Header("Morte")]
    [SerializeField] private float deathDelay = 1f;

    [Header("Drop")]
    public GameObject pointPrefab;

    private Transform target;
    private Transform attackTarget;   // alvo congelado no início do ataque
    private Animator animator;
    private Vector3 lastPosition;
    private float lastAttackTime;
    private bool isDead = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        lastPosition = transform.position;

        var rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    private void Update()
    {
        if (isDead) return;

        target = GetClosestPlayer();
        if (target != null)
        {
            float distance = Vector3.Distance(transform.position, target.position);

            if (distance > stoppingDistance)
            {
                Vector3 dir = (target.position - transform.position).normalized;
                transform.position += dir * speed * Time.deltaTime;

                Vector3 look = target.position; look.y = transform.position.y;
                transform.LookAt(look);
            }
            else
            {
                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    // trava o alvo no momento do ataque
                    attackTarget = target;
                    animator.SetTrigger("Hit");
                    lastAttackTime = Time.time;
                }
            }
        }

        float currentSpeed = (transform.position - lastPosition).magnitude / Time.deltaTime;
        animator.SetFloat("Speed", currentSpeed);
        lastPosition = transform.position;
    }

    public void DealDamage()
    {
        if (attackTarget == null) return;

        float dist = Vector3.Distance(transform.position, attackTarget.position);
        if (dist > attackRange) return;

        Vector3 from = transform.position + Vector3.up * 1.0f;
        Vector3 to = attackTarget.position + Vector3.up * 1.0f;
        if (Physics.Linecast(from, to, out RaycastHit hit))
        {
            // só aplica dano se o que tocamos tem a layer/tag de player
            if (((1 << hit.collider.gameObject.layer) & playerLayer) == 0 &&
                !hit.collider.CompareTag("Player"))
            {
                return; // algo bloqueou
            }
        }

        // 3) Aplica o dano
        var health = attackTarget.GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.TakeDamage(20);
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        animator.SetTrigger("Die");
        StartCoroutine(DieRoutine());
    }

    private IEnumerator DieRoutine()
    {
        yield return new WaitForSeconds(deathDelay);

        if (pointPrefab != null)
        {
            Vector3 pointPos = transform.position + Vector3.up;
            Instantiate(pointPrefab, pointPos, Quaternion.identity);
        }

        Destroy(gameObject);
    }

    private Transform GetClosestPlayer()
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        Transform closest = null;
        float minDist = Mathf.Infinity;
        foreach (var p in players)
        {
            float d = Vector3.Distance(transform.position, p.transform.position);
            if (d < minDist) { minDist = d; closest = p.transform; }
        }
        return closest;
    }
}
