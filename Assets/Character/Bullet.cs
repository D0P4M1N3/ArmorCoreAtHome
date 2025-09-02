using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Tooltip("Time in seconds before the object is destroyed.")]
    public float lifetime = 5f;
    public bool destroyAfterHit = false;
    public int damage = 10;

    public ParticleSystem explosionEffect;

    [Header("Audio")]
    public AudioClip hitSound;
    private AudioSource audioSource;

    private CrosshairUI crosshairUI;

    void Start()
    {
        Destroy(gameObject, lifetime);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        crosshairUI = FindAnyObjectByType<CrosshairUI>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            if (hitSound != null && audioSource != null)
            {
                audioSource.pitch = Random.Range(0.8f, 1.2f);
                audioSource.PlayOneShot(hitSound);

                if (destroyAfterHit)
                {
                    Destroy(gameObject);
                }
            }

            crosshairUI?.Flicker();

            if (explosionEffect != null)
            {
                Instantiate(explosionEffect, transform.position + new Vector3(0,0,0), Quaternion.identity);
            }

            HPHandler hp = collision.gameObject.GetComponent<HPHandler>();
            if (hp != null)
            {
                hp.TakeDamage(damage);
            }
        }


    }
}
