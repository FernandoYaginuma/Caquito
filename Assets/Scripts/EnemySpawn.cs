using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Configurações de Spawn")]
    [SerializeField] private List<Transform> spawnPoints;
    [SerializeField] private GameObject enemyPrefab;

    [Header("Dificuldade")]
    [SerializeField] private float spawnInterval = 3f;      // intervalo inicial
    [SerializeField] private float minSpawnInterval = 1.2f; // intervalo mínimo
    [SerializeField] private float tempoParaAumentar = 15f; // de quanto em quanto tempo dificulta
    [SerializeField] private float deltaSpawn = 0.3f;       // quanto diminui por etapa

    private float tempoDecorrido = 0f;

    private void Start()
    {
        // começa a spawnar com o intervalo inicial
        InvokeRepeating(nameof(SpawnEnemy), 0f, spawnInterval);
    }

    private void Update()
    {
        tempoDecorrido += Time.deltaTime;

        if (tempoDecorrido >= tempoParaAumentar)
        {
            tempoDecorrido = 0f;
            AumentarDificuldade();
        }
    }

    private void AumentarDificuldade()
    {
        if (spawnInterval <= minSpawnInterval)
            return;

        // diminui o intervalo e garante que não passe do mínimo
        spawnInterval = Mathf.Max(minSpawnInterval, spawnInterval - deltaSpawn);

        // reinicia o InvokeRepeating com o novo intervalo
        CancelInvoke(nameof(SpawnEnemy));
        InvokeRepeating(nameof(SpawnEnemy), 0f, spawnInterval);

        Debug.Log($"Dificuldade aumentada. Novo intervalo de spawn: {spawnInterval:F2}s");
    }

    private void SpawnEnemy()
    {
        if (spawnPoints.Count == 0 || enemyPrefab == null)
        {
            Debug.LogWarning("Spawner sem pontos de spawn ou sem prefab definido!");
            return;
        }

        int index = Random.Range(0, spawnPoints.Count);
        Transform spawnPoint = spawnPoints[index];

        Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
    }
}
