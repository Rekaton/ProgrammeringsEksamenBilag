using UnityEngine;
using System.Collections.Generic;

public class Spawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 3f;
    public float difficultyTimer = 0f;
    public List<Vector3> spawnPositions;

    void Start()
    {
        InvokeRepeating("SpawnEnemy", 1f, spawnInterval);
    }

    void Update()
    {
        difficultyTimer += Time.deltaTime;

        if (difficultyTimer > 30f)
        {
            spawnInterval = 2f;
        }
    }

    void SpawnEnemy()
    {
 
        if (spawnPositions.Count == 0)
        {
            Debug.LogWarning("har ikke tilføjet nogle positioner til listen i Unity");
            return; //stopper funktionen
        }

        // Hvis der er 3 positioner i listen, vælger den 0, 1 eller 2.
        int randomIndex = Random.Range(0, spawnPositions.Count);

        // gemmer den valgte position fra listen
        Vector3 position = spawnPositions[randomIndex];

        // spawner
        Instantiate(enemyPrefab, position, Quaternion.identity);
    }
}