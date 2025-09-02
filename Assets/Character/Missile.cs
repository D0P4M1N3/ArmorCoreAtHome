using UnityEngine;
using System.Collections;

public class Missile : MonoBehaviour
{
    private Transform target;
    private float speed;
    public float rotateSpeed = 5f;
    public float lifetime = 5f;

    public int damage = 20;


    [Header("Explosion Settings")]
    public float explosionDelay = 0f;
    public float explosionRadius = 5f;
    public float explosionDuration = 0.2f;
    public LayerMask damageLayer;

    private CapsuleCollider explosionCollider;

    [Header("VFX")]
    public ParticleSystem explosionEffect;

   void Start()
    {
        if (explosionDelay > 0f)
            Invoke(nameof(Explode), explosionDelay);

        // Auto destroy after lifetime
        Invoke(nameof(Explode), lifetime);

        explosionCollider = GetComponent<CapsuleCollider>();
    }

    public void SetTarget(Transform newTarget, float moveSpeed)
    {
        target = newTarget;
        speed = moveSpeed;
    }

    void Update()
    {
        if (target == null) return;

        Vector3 direction = (target.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotateSpeed * Time.deltaTime);

        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            Explode();
        }
    }

    void Explode()
    {
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }

        StartCoroutine(ExplosionRoutine());
    }


    IEnumerator ExplosionRoutine()
    {
        speed = 0f; // stop moving
        explosionCollider.enabled = true;  // enable collider only on explode

        yield return new WaitForSeconds(explosionDuration);

        explosionCollider.enabled = false; // disable again before destruction (optional)

        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & damageLayer) != 0)
        {
            HPHandler hp = other.gameObject.GetComponent<HPHandler>();
            if (hp != null)
            {
                hp.TakeDamage(damage);
            }

        }
    }
}
