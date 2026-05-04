using UnityEngine;

public abstract class Pickup : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 100f;
    const string PLAYER_STRING = "Player";
    [SerializeField] AudioClip pickupSound;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(PLAYER_STRING))
        {
            PlaySound(pickupSound);
            OnPickup(other);
            Destroy(gameObject);
        }
    }
    private void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
    protected abstract void OnPickup(Collider other);

    void PlaySound(AudioClip pickupSound)
    {
        GameObject soundObject = new GameObject("PickupSound");
        soundObject.transform.position = transform.position;

        AudioSource audioSource = soundObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 2D audio, natychmiastowe
        audioSource.pitch = Random.Range(0.8f, 1.2f);
        audioSource.PlayOneShot(pickupSound);

        Destroy(soundObject, pickupSound.length); // zniszcz po odtworzeniu
    }


}
