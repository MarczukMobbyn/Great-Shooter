using System.Collections;
using UnityEngine;

public class SpawnGate : MonoBehaviour
{
    [SerializeField] float spawnEnemyInterval = 5f;
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] Transform spawnPoint;

    PlayerHealth playerHealth;

    private void Awake()
    {
        playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (playerHealth == null)
        {
            Debug.LogError("PlayerHealth not found in the scene.");
        }
    }
    private void Start()
    {
        if (!playerHealth) return;
        StartCoroutine(SpawnEnemyRoutine());
    }
    IEnumerator SpawnEnemyRoutine()
    {
        while (playerHealth)
        {
            //playerHealth = FindFirstObjectByType<PlayerHealth>();
            Instantiate(enemyPrefab, spawnPoint.position, transform.rotation);
            yield return new WaitForSeconds(spawnEnemyInterval);
        }
    }


}
