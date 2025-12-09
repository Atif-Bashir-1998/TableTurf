using UnityEngine;

public class Gun : MonoBehaviour
{
    public Transform bulletSpawnPoint;
    public GameObject bulletPrefab;
    public float bulletSpeed = 10f;

    [SerializeField] private AudioClip bulletSoundClip;
    [SerializeField] private ParticleSystem muzzleFlash;

    [Header("Audio")]
    [Tooltip("The sound clip to play when the weapon fires.")]
    [SerializeField] private AudioClip fireSoundClip;
    [Tooltip("The AudioSource component on the weapon/player.")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private float fireVolume = 0.6f;


    void Start()
    {
        // Safety check to ensure the AudioSource is present
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    public void Shoot(Vector3 targetDirection)
    {
        if (audioSource != null && fireSoundClip != null)
        {
            // Use PlayOneShot to play the fire sound without interrupting music or other effects
            audioSource.PlayOneShot(fireSoundClip, fireVolume);
        }
        // Instantiate the bullet
        var bulletObject = Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
        
        // Ensure the bullet has a Rigidbody to apply force
        Rigidbody bulletRigidbody = bulletObject.GetComponent<Rigidbody>();
        if (bulletRigidbody != null)
        {
            // The -targetDirection is correct based on your Soldier script's DelayedShoot
            bulletRigidbody.linearVelocity = -targetDirection * bulletSpeed;
        }
        else
        {
            Debug.LogError("Bullet Prefab is missing a Rigidbody component!");
        }

        muzzleFlash.Play();
        // SoundFXManager.instance.PlaySoundFXClip(bulletSoundClip, transform);
    }
}