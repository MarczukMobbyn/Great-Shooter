using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] GameObject robotExplosionVFX;
    [SerializeField] int startingHealth = 3;
    
    int currentHealth;
    AudioSource audioSource;
    [SerializeField] AudioClip enemyDieSound;
    GameManager gameManager;

    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        gameManager.AdjustEnemiesLeft(1);
        currentHealth = startingHealth;
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = enemyDieSound;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            gameManager.AdjustEnemiesLeft(-1);
            Die();
        }
    }

    public void Die()
    {
        // Handle enemy death (e.g., play animation, destroy object, etc.)
        if (robotExplosionVFX != null)
        {
            Instantiate(robotExplosionVFX, transform.position, Quaternion.identity);
        }
        if (enemyDieSound != null)
        {
            GameObject soundObject = new GameObject("EnemyDieSound");
            soundObject.AddComponent<AudioSource>();
            AudioSource audioSource = soundObject.GetComponent<AudioSource>();
            audioSource.pitch = Random.Range(0.8f, 1.2f); // Randomize pitch for variation
            audioSource.PlayOneShot(enemyDieSound);
            Destroy(soundObject, enemyDieSound.length); // Destroy the sound object after the sound has played
        }
        Destroy(gameObject); // Destroy the enemy game object
    }


}
