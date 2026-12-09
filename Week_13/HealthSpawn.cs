using UnityEngine;
using System.Collections;

public class SpawnHealth : MonoBehaviour
{
    public GameObject healthPrefab;
    public float spawnRangeX;
    public float spawnRangeY;
    public bool isSpawning = true;

    void Start()
    {
        StartCoroutine(SpawnHealthNow());
    }

    public void StartSpawning()
    {
        if (!isSpawning)
        {
            isSpawning = true;
            StartCoroutine(SpawnHealthNow());
        }
    }

    IEnumerator SpawnHealthNow()
    {
        while (isSpawning == true)
        {
            Spawn();
            yield return new WaitForSeconds(10f);
        }
    }

    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        Destroy(Instantiate(healthPrefab, spawnPosition, Quaternion.identity), 10f);
    }
}