using UnityEngine;

public class WeaponPickup : Pickup
{
    [SerializeField] WeaponSO weaponSO;

    protected override void OnPickup(Collider other) 
    { 
        ActiveWeapon activeWeapon = other.GetComponentInChildren<ActiveWeapon>();
        if (activeWeapon != null)
        {
            activeWeapon.SwitchWeapon(weaponSO);
            Destroy(gameObject);
        }

    }
}
