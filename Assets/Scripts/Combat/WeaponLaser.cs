using UnityEngine;

public class WeaponLaser : WeaponBase
{
    [SerializeField] private float radius = 0.5f; //범위
    [SerializeField] private Transform muzzle;
    [SerializeField] private float range = 20f;
    [SerializeField] private LayerMask targetLayer;      // Enemy

    [SerializeField] private GameObject beamEffectPrefab;   // 에셋 이펙트 프리팹
    [SerializeField] private float effectLifeTime = 1f;      // 이펙트 유지 시간

    [SerializeField] private GameObject hitEffectPrefab;
    [SerializeField] private float hitEffectLifeTime = 1f;
    [SerializeField] private SfxType shootSfx = SfxType.None;
    [SerializeField] private SfxType hitSfx = SfxType.None;
    protected override void Fire()
    {
        //throw new System.NotImplementedException();
        RaycastHit[] hits = Physics.SphereCastAll(
            muzzle.position,
            radius,
            muzzle.forward,
            range,
            targetLayer
            );

        foreach ( RaycastHit hit in hits )
        {
            if (hit.collider.TryGetComponent(out IDamageable target)) //!@#
                target.TakeDamage(weaponDamage);

            SpawnHitEffect(hit);
            
        }
        //&*(
        //GameObject fx = Instantiate(beamEffectPrefab, muzzle.position, muzzle.rotation);
        GameObject fx = PoolManager.Instance.Get(beamEffectPrefab, muzzle.position, muzzle.rotation);
        fx.transform.SetParent(muzzle);
        PlayShootSound();
        //Destroy(fx, effectLifeTime);///$%^
        PoolManager.Instance.Release(fx, effectLifeTime);///$%^

        // 확인용: Scene 창에 빨간 선 0.5초
        Debug.DrawRay(muzzle.position, muzzle.forward * range, Color.red, 0.5f);


    }

    private void SpawnHitEffect(RaycastHit hit)
    {
        if (hitEffectPrefab == null) return;

        Vector3 point = hit.point;
        // 처음부터 겹쳐 있던 적은 point가 (0,0,0)으로 나와서 따로 처리
        if (hit.distance == 0f)
            point = hit.collider.ClosestPoint(muzzle.position);

        Quaternion rot = Quaternion.LookRotation(-muzzle.forward);   // 레이저 반대 방향으로 튐

        //&*(
        //GameObject fx = Instantiate(hitEffectPrefab, point, rot);
        GameObject fx = PoolManager.Instance.Get(hitEffectPrefab, point, rot);
        PlayHitSound();
        //Destroy(fx, hitEffectLifeTime);///$%^
        PoolManager.Instance.Release(fx, hitEffectLifeTime);///$%^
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

    private void OnDrawGizmosSelected()
    {
        if (muzzle == null) return;
        Gizmos.color = Color.red;

        Vector3 start = muzzle.position;
        Vector3 end = muzzle.position + muzzle.forward * range;

        // 시작 / 끝 원
        Gizmos.DrawWireSphere(start, radius);
        Gizmos.DrawWireSphere(end, radius);

        // 가장자리 4줄 (총구 기준 위/아래/좌/우로 radius만큼 떨어진 선)
        Vector3 up = muzzle.up * radius;
        Vector3 right = muzzle.right * radius;

        Gizmos.DrawLine(start + up, end + up);
        Gizmos.DrawLine(start - up, end - up);
        Gizmos.DrawLine(start + right, end + right);
        Gizmos.DrawLine(start - right, end - right);
    }

}
