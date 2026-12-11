using UnityEngine;
using UnityEngine.XR;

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

    private Collider col;
    private MeshRenderer[] meshes;
    private bool hasHit;

    private void Awake()
    {
        col = GetComponent<Collider>();
        meshes = GetComponentsInChildren<MeshRenderer>();   // 총알 몸체 (TrailRenderer는 포함 안 됨)
    }

    public void Init(float damage) //!@# 이초기화는 언제 싱행되는거지
    {
        this.damage = damage; //데미지 초기화
        hasHit = false; //충돌판정 초기화

        if (col != null) col.enabled = true; //콜라이더 재설정
        foreach (var m in meshes) m.enabled = true; //이미지 재설정
        if (trail != null) { trail.Clear(); trail.emitting = true; } //트레일 재설정

        //Destroy(gameObject, lifeTime);///$%^
        PoolManager.Instance.Release(gameObject, lifeTime);///$%^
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
        HideAndRelease();
        //DetachTrail();
        //Destroy(gameObject); ///$%^
        PoolManager.Instance.Release(gameObject); ///$%^
    }

    private void SpawnHitEffect(Collider other)
    {
        if (hitEffectPrefab == null) return;

        Vector3 hitPoint = other.ClosestPoint(transform.position);       // 맞은 표면 위치
        Quaternion hitRot = Quaternion.LookRotation(-transform.forward);   // 날아온 반대 방향
        //&*(
        GameObject fx = PoolManager.Instance.Get(hitEffectPrefab, hitPoint, hitRot);
        //Destroy(fx, hitEffectLifeTime);///$%^
        PoolManager.Instance.Release(fx, hitEffectLifeTime);///$%^
    }

    //트레일 이펙트 바로 사라져서어색함방지
    //private void DetachTrail()
    //{
    //    if (trail == null) return;
    //    trail.transform.SetParent(null);           // 총알에서 떼어내기
    //    //Destroy(trail.gameObject, trail.time);      // 꼬리 길이만큼 기다렸다 삭제///$%^
    //    PoolManager.Instance.Release(trail.gameObject, trail.time);      // 꼬리 길이만큼 기다렸다 삭제///$%^
    //}

    private void HideAndRelease()
    {
        //꼬리 끔
        if (col != null) col.enabled = false;
        foreach (var m in meshes) m.enabled = false;
        if (trail != null) trail.emitting = false;            // 새 꼬리는 안 만들고, 있던 꼬리는 서서히 사라짐

        float wait = trail != null ? trail.time : 0f; //!@#
        PoolManager.Instance.Release(gameObject, wait);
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
