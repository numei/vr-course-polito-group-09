using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Gunshot : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform bulletPosition;
    [SerializeField] private float shootDelay = 0.2f;
    [Range(0, 3000), SerializeField] private float bulletSpeed;
    
    [Space, SerializeField] private AudioSource audioSource;
    
    private float lastShot;
    
    public void Shoot()
    
    {
        if (lastShot > Time.time) return;
        
        lastShot = Time.time + shootDelay;
        
        GunShotAudio();
        
        var bulletPrefab = Instantiate(bullet, bulletPosition.position, bulletPosition.rotation);
        
        var bulletRB = bulletPrefab.GetComponent<Rigidbody>();

        // A simulated controller can overlap the player capsule. Ignore only the
        // emitting prop and its current holder, leaving the scene colliders intact.
        if (bulletPrefab.TryGetComponent(out Collider hitbox) && TryGetComponent(out XRGrabInteractable grab))
        {
            foreach (var propCollider in grab.colliders)
                Physics.IgnoreCollision(hitbox, propCollider);

            var player = grab.firstInteractorSelecting?.transform.GetComponentInParent<CharacterController>();
            if (player != null)
                Physics.IgnoreCollision(hitbox, player);
        }
        
        var direction = bulletPrefab.transform.TransformDirection(Vector3.forward);
        
        bulletRB.AddForce(direction * bulletSpeed);
        
        Destroy(bulletPrefab, 5f);
    }

    private void GunShotAudio()
    
    {
        var random = Random.Range(0.8f, 1.2f);
        audioSource.pitch = random;
        
        audioSource.Play();
    }

}
