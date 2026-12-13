using UnityEngine;

public class Target : MonoBehaviour
{
    private AudioSource _audioSource;

    [SerializeField] private GameObject _hitMarkPrefab;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Bullet"))
        {
            // Get collision position
            ContactPoint contact = other.GetContact(0);

            // Create hit mark
            GameObject hitMark = Instantiate(
                _hitMarkPrefab,
                contact.point + contact.normal * 0.001f,
                Quaternion.LookRotation(contact.normal),
                transform
            );

            // Destroy hit mark after 3 seconds
            Destroy(hitMark, 3f);

            // Play hit sound
            _audioSource.pitch = Random.Range(0.8f, 1.2f);
            _audioSource.Play();

            // Destroy bullet
            Destroy(other.gameObject);
        }
    }
}