using StarterAssets;
using UnityEngine;
using UnityEngine.AI;

public class Robot : MonoBehaviour
{
    NavMeshAgent agent;
    FirstPersonController playerController;
    EnemyHealth enemyHealth;

    const string playerString = "Player";

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        agent = GetComponent<NavMeshAgent>();
    }
    private void Start()
    {
        playerController = FindFirstObjectByType<FirstPersonController>();
        if (playerController == null)
        {
            Debug.Log("PlayerController not found in the scene.");
        }
    }

    private void Update()
    {
        if (playerController != null)
        {
            agent.SetDestination(playerController.transform.position);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerString))
        {
            enemyHealth.Die();
        }
    }
}
