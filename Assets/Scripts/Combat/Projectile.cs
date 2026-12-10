using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed=10f;
    [SerializeField] private float lifeTime = 3f;

    [SerializeField] private float damage;

    [SerializeField] private TrailRenderer trail;

    [SerializeField] private GameObject hitEffectPrefab;
    [SerializeField] private float hitEffectLifeTime = 1f;


    [SerializeField] private SfxType shootSfx = SfxType.None;
    [SerializeField] private SfxType hitSfx = SfxType.None;

    public void Init(float damage)
    {
        this.damage = damage;
        Destroy(gameObject, lifeTime);///$%^
    }

    private void OnEnable()
    {
        PlayShootSound();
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

        SpawnHitEffect(other);
        PlayHitSound();
        DetachTrail();
        Destroy(gameObject); ///$%^
    }

    private void SpawnHitEffect(Collider other)
    {
        if (hitEffectPrefab == null) return;

        Vector3 hitPoint = other.ClosestPoint(transform.position);       // 맞은 표면 위치
        Quaternion hitRot = Quaternion.LookRotation(-transform.forward);   // 날아온 반대 방향
        //&*(
        GameObject fx = Instantiate(hitEffectPrefab, hitPoint, hitRot);
        Destroy(fx, hitEffectLifeTime);///$%^
    }

    //트레일 이펙트 바로 사라져서어색함방지
    private void DetachTrail()
    {
        if (trail == null) return;
        trail.transform.SetParent(null);           // 총알에서 떼어내기
        Destroy(trail.gameObject, trail.time);      // 꼬리 길이만큼 기다렸다 삭제///$%^
    }
    private void PlayShootSound()
    {
        if (shootSfx == SfxType.None) return;                  // 설정 안 했으면 무시
        SoundManager.Instance.PlaySFX(shootSfx);
    }

    private void PlayHitSound()
    {
        if (hitSfx == SfxType.None) return;                  // 설정 안 했으면 무시
        SoundManager.Instance.PlaySFX(hitSfx);
    }
}
