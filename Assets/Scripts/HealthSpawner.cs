using System.Collections.Generic;
using UnityEngine;

public class HealthSpawner : MonoBehaviour
{
    [Header("Configuração")]
    [SerializeField] private GameObject healthPickupPrefab;
    [SerializeField] private List<Transform> spawnPoints = new List<Transform>();

    [Header("Spawn")]
    [SerializeField] private float spawnInterval = 20f; // a cada quantos segundos tenta spawnar
    [SerializeField] private int maxActivePickups = 1;  // máximo de power-ups simultâneos

    private float timer = 0f;
    private List<GameObject> activePickups = new List<GameObject>();

    private void Update()
    {
        activePickups.RemoveAll(p => p == null);

        // Se já tem o máximo em cena, não faz nada
        if (activePickups.Count >= maxActivePickups)
            return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnHealthPickup();
        }
    }

    private void SpawnHealthPickup()
    {
        if (healthPickupPrefab == null || spawnPoints.Count == 0)
        {
            Debug.LogWarning("HealthPickupSpawner: falta prefab ou pontos de spawn.");
            return;
        }

        int index = Random.Range(0, spawnPoints.Count);
        Transform spawnPoint = spawnPoints[index];

        GameObject pickup = Instantiate(healthPickupPrefab, spawnPoint.position, spawnPoint.rotation);
        activePickups.Add(pickup);
    }
}
