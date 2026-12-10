using UnityEngine;
using System.Collections;

public class SpawnEnemy : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnRange = 5f;
    public bool isSpawning = true;

    void Start()
    {
        StartCoroutine(SpawnEnemyNow());
    }

    void Update()
    {

    }

    IEnumerator SpawnEnemyNow()
    {
        while (true)
        {
            if (isSpawning == true)
            {
                Spawn();
            }

            yield return new WaitForSeconds(3f);
        }
    }

    void Spawn()
    {
        float randomX = Random.Range(-spawnRange, spawnRange);
        float randomY = Random.Range(-spawnRange, spawnRange);

        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        Destroy(Instantiate(enemyPrefab, spawnPosition, Quaternion.identity), 5f);
    }
}
