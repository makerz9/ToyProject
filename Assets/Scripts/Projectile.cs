using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed=10f;
    [SerializeField] private float lifeTime = 3f;

    private float damage;

    public void Init(float damage)
    {
        this.damage = damage;
        Destroy(gameObject, lifeTime);
    }


    // Update is called once per frame
    void Update()
    {
        Vector3 forwardDir = transform.rotation * Vector3.forward;
        transform.position += forwardDir * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out IDamageable target))
        {
            target.TakeDamage(damage);
        }
        Destroy(gameObject);
    }
}
