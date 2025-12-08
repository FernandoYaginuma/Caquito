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
    [SerializeField] private float attackRange = 1.7f;          // alcance do golpe
    [SerializeField] private LayerMask playerLayer = ~0;        // defina para a layer do Player se quiser

    [Header("Morte")]
    [SerializeField] private float deathDelay = 1f;

    [Header("Drop")]
    public GameObject pointPrefab;

    private Transform target;
    private Transform attackTarget;   // alvo travado no início do ataque
    private Animator animator;
    private Rigidbody rb;
    private Vector3 lastPosition;
    private float lastAttackTime;
    private bool isDead = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();

        // Física normal
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        lastPosition = transform.position;
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        target = GetClosestPlayer();
        Vector3 horizontalVelocity = Vector3.zero;

        if (target != null)
        {
            // Posição do player, mas com o MESMO Y do inimigo (ignora altura do pulo)
            Vector3 targetPos = target.position;
            targetPos.y = transform.position.y;

            Vector3 toTarget = targetPos - transform.position;
            float distance = toTarget.magnitude;
            Vector3 dirXZ = toTarget.normalized;

            if (distance > stoppingDistance)
            {
                // anda só no plano XZ
                horizontalVelocity = dirXZ * speed;

                // olha para o player no plano
                transform.LookAt(targetPos);
            }
            else
            {
                // parado horizontalmente, só gravidade age
                horizontalVelocity = Vector3.zero;

                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    attackTarget = target;
                    animator.SetTrigger("Hit");
                    lastAttackTime = Time.time;
                }
            }
        }

        // aplica velocidade horizontal, mantendo o Y da física (gravidade)
        rb.linearVelocity = new Vector3(horizontalVelocity.x, rb.linearVelocity.y, horizontalVelocity.z);

        // atualiza animação de velocidade (horizontal)
        Vector3 horizontalDelta = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        float currentSpeed = horizontalDelta.magnitude;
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
            // só aplica dano se realmente acertar o player
            if (((1 << hit.collider.gameObject.layer) & playerLayer) == 0 &&
                !hit.collider.CompareTag("Player"))
            {
                return;
            }
        }

        var health = attackTarget.GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.TakeDamage(30);
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true; // congela pra animação de morte
        }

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
            if (d < minDist)
            {
                minDist = d;
                closest = p.transform;
            }
        }
        return closest;
    }
}
