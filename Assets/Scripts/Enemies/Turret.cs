using System.Collections;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] Transform turretHead;
    [SerializeField] Transform playerCameraRootTarget;
    [SerializeField] Transform projectileSpawnPoint;
    [SerializeField] GameObject hitPrefab;
    [SerializeField] float fireRate = 2f;
    [SerializeField] int damage = 2;

    PlayerHealth playerHealth;

    private void Start()
    {
        playerHealth = FindFirstObjectByType<PlayerHealth>();
        StartCoroutine(FireRoutine());
    }

    private void Update()
    {
        turretHead.LookAt(playerCameraRootTarget);
    }

    IEnumerator FireRoutine()
    {
        while(playerHealth)
        {
            yield return new WaitForSeconds(fireRate);
            Quaternion projectileRotation = Quaternion.identity;
            if (playerCameraRootTarget)
            {
                projectileRotation = Quaternion.LookRotation(playerCameraRootTarget.position - projectileSpawnPoint.position);
            }
            ProjectileScript projectile = Instantiate(projectilePrefab, projectileSpawnPoint.position, projectileRotation).GetComponent<ProjectileScript>();
            projectile.Init(damage, hitPrefab);

        }
    }
}
