using UnityEngine;

public class WeaponSaw : WeaponBase
{
    [SerializeField] private Transform blade;           // 회전할 톱날 (MeleeWeapon 대신)
    [SerializeField] private float rotateSpeed = 1440f;  // 초당 회전 각도

    [SerializeField] private float range = 2f;
    [SerializeField] private LayerMask targetLayer;   // Inspector에서 Enemy 선택

    [SerializeField] private Transform hitPoint;//공격범위 위치지정

    [SerializeField] private float pulseAmount = 0.1f;   // 최대 10% 커짐
    [SerializeField] private float pulseSpeed = 1f;     // 왕복 속도

    private Vector3 HitCenter => hitPoint != null ? hitPoint.position : transform.position;

    private Vector3 bladeBaseScale;

    [SerializeField] private GameObject hitEffectPrefab;
    [SerializeField] private float hitEffectLifeTime = 1f;

    [SerializeField] private AudioSource loopSource;
    [SerializeField] private SfxType hitSfx = SfxType.None;

    private void Awake()
    {
        bladeBaseScale = blade.localScale;                    // 원래 크기 기억
    }

    protected override void Fire()
    {
        //근접무기용
        Collider[] hits = Physics.OverlapSphere(HitCenter, range, targetLayer);

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out IDamageable target))
                target.TakeDamage(weaponDamage);

            SpawnHitEffect(hit);
            
        }

        if(hits.Length > 0)
        {
            PlayHitSound();
        }


    }

    protected override void Update()
    {
        base.Update();                                   // 쿨타임 감소 (필수!)

        if (isHolding)
        {

            blade.Rotate(0f, rotateSpeed * Time.deltaTime, 0f);   // Y축 회전
            float pulse = 1f + Mathf.PingPong(Time.time * pulseSpeed, pulseAmount);   // 1.0 ~ 1.1
            blade.localScale = bladeBaseScale * pulse;

            if (loopSource != null && !loopSource.isPlaying)
            {
                loopSource.Play();
            }
        }
        else
        {
            blade.localScale = bladeBaseScale;

            if (loopSource != null && loopSource.isPlaying)
                loopSource.Stop();                         // 떼면 멈춤
        }
            
    }

    private void SpawnHitEffect(Collider other)
    {
        Debug.Log($"[{name}] 이펙트 시도 / 프리팹: {(hitEffectPrefab == null ? "없음" : hitEffectPrefab.name)}");
        if (hitEffectPrefab == null) return;

        Vector3 hitPoint = other.ClosestPoint(HitCenter);                    //!@# 톱날 중심에서 가장 가까운 적 표면
        Vector3 dir = (hitPoint - HitCenter).normalized;              //!@# 중심 → 맞은 자리 방향

        // 중심이 적 안에 들어가 있으면 방향이 0이 됨 → 톱 앞쪽으로 대신
        if (dir == Vector3.zero) dir = transform.forward;

        //&*(
        GameObject fx = Instantiate(hitEffectPrefab, hitPoint, Quaternion.LookRotation(dir)); //!@#
        Destroy(fx, hitEffectLifeTime); ///$%^
    }


    private void PlayHitSound()
    {
        if (hitSfx == SfxType.None) return;                  // 설정 안 했으면 무시
        SoundManager.Instance.PlaySFX(hitSfx);
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(HitCenter, range);
    }
}
