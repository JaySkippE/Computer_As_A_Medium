using UnityEngine;
using System.Collections;
public class Enemy : MonoBehaviour
{
    public int enemyHealth = 10;
    bool isDead = false;
   
    public GameObject deathMessage; //Variable for enemy death message

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    // Update is called once per frame
    void Update()
    {
        Death();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Sword"))
        {
            enemyHealth -= 10;
        }
        if (other.CompareTag("Bullet"))
        {
            enemyHealth -= 10;
        }
    }
    void Death()
    {
        if (enemyHealth <= 0 && !isDead)
        {
            isDead = true;
            StartCoroutine(DeathSequence());
        }
    }
    IEnumerator DeathSequence()
        {

            //Spawns and stores message as a variable, so it can be destroyed after
            GameObject deathMessageSpawn = Instantiate(deathMessage, transform.position + new Vector3(0, 1f, 0), Quaternion.identity);

        //Wait for 2 seconds
        yield return new WaitForSeconds(2f);


        Destroy(deathMessageSpawn);

            //Despawns enemy
            Destroy(gameObject);

        }
   
}