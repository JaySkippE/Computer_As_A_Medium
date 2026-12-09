using UnityEngine;

public class StopSpawn : MonoBehaviour
{
    public SpawnEnemy spawner;
    public SpawnHealth healthSpawner;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
     if (other.CompareTag("Player"))
        {
            spawner.isSpawning = false;
            healthSpawner.isSpawning = false;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Invoke("RestartSpawning", 2f);
        }
    }
    void RestartSpawning()
    {
        spawner.StartSpawning();
        healthSpawner.StartSpawning();
    }

}

