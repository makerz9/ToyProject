using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed=10f;
    [SerializeField] private float lifeTime = 3f;

    [SerializeField] private float damage;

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
        Debug.Log($"총알이 {other.name}에 닿음");
        if (other.TryGetComponent(out IDamageable target))
            target.TakeDamage(damage);
        Destroy(gameObject);
    }
}
