using StarterAssets;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ActiveWeapon : MonoBehaviour
{
    [SerializeField] WeaponSO startingWeapon;
    [SerializeField] Cinemachine.CinemachineVirtualCamera virtualCamera;
    [SerializeField] float zoomSpeed = 5f;
    [SerializeField] GameObject zoomVignete;
    [SerializeField] TMP_Text ammoText;

    Animator animator;
    StarterAssetsInputs starterAssetsInputs;
    FirstPersonController firstPersonController;
    WeaponSO currentWeaponSO;

    AudioClip shootSound;
    AudioSource audioSource;

    const string SHOOT_STRING = "Shoot";
    Weapon currentWeapon;

    float coolDownTimer = 0f;

    float defaultFOV;
    float defaultRotationSpeed;
    int currentAmmo;

    private void Start()
    {
        SwitchWeapon(startingWeapon);
    }

    private void Awake()
    {
        starterAssetsInputs = GetComponentInParent<StarterAssetsInputs>();
        animator = GetComponent<Animator>();
        defaultFOV = Camera.main.fieldOfView;
        firstPersonController = GetComponentInParent<FirstPersonController>();
        defaultRotationSpeed = firstPersonController.RotationSpeed;
        audioSource = GetComponent<AudioSource>();
    }

    public void AdjustAmmo(int amount)
    {
        currentAmmo += amount;
        if (currentAmmo >= currentWeaponSO.MagazineSize)
        {
            currentAmmo = currentWeaponSO.MagazineSize;
        }
        ammoText.text = currentAmmo.ToString("D2");
    }

    public void SwitchWeapon(WeaponSO weaponSO)
    {
        if (currentWeapon != null)
        {
            Destroy(currentWeapon.gameObject);
        }

        Weapon newWeapon = Instantiate(weaponSO.weaponPrefab, transform).GetComponent<Weapon>();
        this.currentWeaponSO = weaponSO;
        currentWeapon = newWeapon;
        
        currentAmmo = 0;
        AdjustAmmo(currentWeaponSO.MagazineSize);
        shootSound = currentWeaponSO.ShootSound;
        audioSource.clip = shootSound;
    }

    void Update()
    {
        coolDownTimer += Time.deltaTime;
        HandleShoot();
        HandleZoom();
    }

    private void HandleShoot()
    {
        // Jeœli gracz nie trzyma przycisku strza³u, zatrzymaj dŸwiêk i zakoñcz
        if (!starterAssetsInputs.shoot)
        {
            if (audioSource.isPlaying && currentWeaponSO.IsAutomatic)
            {
                audioSource.Stop(); // Zatrzymaj dŸwiêk, gdy gracz puœci przycisk
            }
            return;
        }

        // Jeœli broñ jest gotowa do strza³u i ma amunicjê
        if (coolDownTimer >= currentWeaponSO.FireRate && currentAmmo > 0)
        {
            coolDownTimer = 0f;
            currentWeapon.Shoot(currentWeaponSO);
            animator.Play(SHOOT_STRING, 0, 0f);
            AdjustAmmo(-1); // Zmniejsz liczbê amunicji

            // Odtwarzaj dŸwiêk w pêtli dla automatycznych broni
            if (currentWeaponSO.IsAutomatic)
            {
                if (!audioSource.isPlaying) // Upewnij siê, ¿e dŸwiêk nie jest ju¿ odtwarzany
                {
                    audioSource.loop = true;
                    audioSource.pitch = Random.Range(0.8f, 1.2f); // Losowy pitch dla realizmu
                    audioSource.Play();
                }
            }
            else
            {
                // Dla broni nieautomatycznych odtwórz dŸwiêk jednorazowo
                audioSource.loop = false;
                audioSource.pitch = Random.Range(0.8f, 1.2f); // Losowy pitch dla realizmu
                audioSource.PlayOneShot(shootSound);
                starterAssetsInputs.shoot = false; // Resetuj wejœcie po strzale
            }
        }
    }

    void HandleZoom()
    {
        if (!currentWeaponSO.CanZoom)
        {
            starterAssetsInputs.zoom = false; // Reset zoom input if weapon cannot zoom
            return;
        }

        if (!starterAssetsInputs.zoom) return;

        starterAssetsInputs.zoom = false; // Reset zoom input after using it

        MeshRenderer weaponMesh = currentWeapon.GetComponentInChildren<MeshRenderer>();
        if (Camera.main.fieldOfView == defaultFOV)
        {
            virtualCamera.m_Lens.FieldOfView = currentWeaponSO.ZoomAmount;
            firstPersonController.SetRotationSpeed(currentWeaponSO.ZoomRotationSpeed);
            weaponMesh.enabled = false;
        }
        else
        {
            virtualCamera.m_Lens.FieldOfView = defaultFOV;
            firstPersonController.SetRotationSpeed(defaultRotationSpeed);
            weaponMesh.enabled = true;
        }

        zoomVignete.SetActive(!zoomVignete.activeSelf);

    }
}
