using UnityEngine;

public class Gun : MonoBehaviour
{
    public Transform bulletSpawnPoint;
    public GameObject bulletPrefab;
    public float bulletSpeed = 10f;

    [SerializeField] private AudioClip bulletSoundClip;
    [SerializeField] private ParticleSystem muzzleFlash;


    public void Shoot(Vector3 targetDirection)
    {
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