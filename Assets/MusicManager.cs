using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;

    private static MusicManager[] instances;

    private void Awake()
    {
        instances = FindObjectsByType<MusicManager>(FindObjectsSortMode.None);
        if (instances.Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject); // Nie niszcz obiektu podczas zmiany sceny
    }

    private void Start()
    {
        if (musicSource == null)
        {
            musicSource = GetComponent<AudioSource>();
        }
        musicSource.loop = true;
        musicSource.Play();
    }
}