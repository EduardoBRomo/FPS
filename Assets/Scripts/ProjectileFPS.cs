using UnityEngine;

public class ProjectileFPS : MonoBehaviour
{
    Rigidbody rb;
    private bool hasImpacted;

    private WeaponFPS weapon;

    [SerializeField, Range(1f, 20f)] private float projectileSpeed;
    [SerializeField, Range(1f, 10f)] private float projectileLifeTime;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        weapon = FindFirstObjectByType<WeaponFPS>();

        Destroy(gameObject, projectileLifeTime);
    }

    private void Update()
    {
        rb.linearVelocity = transform.forward * projectileSpeed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasImpacted) return;
        hasImpacted = true;

        Collider col = collision.collider;

        if (col.TryGetComponent(out PracticeTargetFPS currentTarget))
        {
            currentTarget.RegisterHit();

            if (weapon != null)
            {
                weapon.AddPoints();
            }
        }

        Destroy(gameObject);
    }
}