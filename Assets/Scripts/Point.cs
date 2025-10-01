using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Point : MonoBehaviour
{
    [Header("Oscilação")]
    [SerializeField] private float amplitude = 0.25f;   // altura
    [SerializeField] private float frequency = 2f;      // Hz (ciclos por segundo)

    [Header("Rotação (opcional)")]
    [SerializeField] private bool rotate = true;
    [SerializeField] private float rotateSpeed = 50f;   // graus/seg

    [Header("Leve atração ao Player (opcional)")]
    [SerializeField] private bool softMagnetToPlayer = false;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private float magnetRange = 3f;
    [SerializeField] private float magnetSpeed = 2f;

    [SerializeField] private int points = 1;

    private Vector3 basePos;
    private float seed;
    private Transform player; // cache opcional

    private void Awake()
    {
        basePos = transform.position;
        seed = Random.value * 10f; // desfasa itens múltiplos
    }

    private void Update()
    {
        // bobbing
        float y = Mathf.Sin((Time.time + seed) * Mathf.PI * 2f * frequency) * amplitude;
        Vector3 targetPos = basePos + new Vector3(0f, y, 0f);

        // leve imã para player (opcional)
        if (softMagnetToPlayer)
        {
            if (player == null)
            {
                var go = FindClosestWithTag(playerTag);
                if (go != null) player = go.transform;
            }
            if (player != null)
            {
                float d = Vector3.Distance(transform.position, player.position);
                if (d < magnetRange)
                {
                    // move um pouco em direção ao player
                    targetPos = Vector3.MoveTowards(targetPos, player.position + Vector3.up * 1.2f, magnetSpeed * Time.deltaTime);
                }
            }
        }

        transform.position = targetPos;

        // rotação opcional
        if (rotate)
            transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World);
    }

    private GameObject FindClosestWithTag(string tag)
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag(tag);
        GameObject closest = null;
        float min = Mathf.Infinity;
        foreach (var o in objs)
        {
            float d = (o.transform.position - transform.position).sqrMagnitude;
            if (d < min)
            {
                min = d;
                closest = o;
            }
        }
        return closest;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        ScoreManager.Instance.AddPoints(1);

        Destroy(gameObject);
    }
}
