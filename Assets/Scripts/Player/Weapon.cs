using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] ParticleSystem muzzleFlash;
    [SerializeField] LayerMask interactionLayers;

    Cinemachine.CinemachineImpulseSource impulseSource;

    private void Awake()
    {
        impulseSource = GetComponent<Cinemachine.CinemachineImpulseSource>();
    }

    public void Shoot(WeaponSO weaponSO)
    {
        RaycastHit hit;
        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }
        impulseSource?.GenerateImpulse();

        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, Mathf.Infinity, interactionLayers, QueryTriggerInteraction.Ignore))
        {
            //Hit Particles
            Vector3 hitPoint = hit.point;
            Instantiate(weaponSO.hitVFXPrefab, hitPoint, Quaternion.identity);


            //If hit collider is enemy, then enemy takes damage
            EnemyHealth enemyHealth = hit.collider.GetComponentInParent<EnemyHealth>();
            enemyHealth?.TakeDamage(weaponSO.Damage);
        }
    }
}
