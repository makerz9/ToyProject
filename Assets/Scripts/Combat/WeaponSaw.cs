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
        }
        else
        {
            blade.localScale = bladeBaseScale;
        }
            
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(HitCenter, range);
    }
}
