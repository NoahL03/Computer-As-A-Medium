using UnityEngine;
using System.Collections;

public class SpawnHealthPack : MonoBehaviour
{
    public GameObject healthPackPrefab;
    public float spawnRange = 5f;

    void Start()
    {
        StartCoroutine(SpawnHealthPackNow());
    }

    IEnumerator SpawnHealthPackNow()
    {
        while (true)
        {
            Spawn();
            yield return new WaitForSeconds(5f);
        }
    }

    void Spawn()
    {
        float randomX = Random.Range(-spawnRange, spawnRange);
        float randomY = Random.Range(-spawnRange, spawnRange);

        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        Instantiate(healthPackPrefab, spawnPosition, Quaternion.identity);
    }
}