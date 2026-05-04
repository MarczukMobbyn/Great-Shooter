using UnityEngine;

public class ProjectileScript : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] float projectileForce = 10f;
    
    GameObject hitPrefab;
    int damage;

    const string PLAYER_TAG = "Player";

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        rb.linearVelocity = transform.forward * projectileForce;
    }

    public void Init(int damage, GameObject hitPrefab)
    {
        this.damage = damage;
        this.hitPrefab = hitPrefab;
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
        playerHealth?.TakeDamage(damage);
        Instantiate(hitPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
