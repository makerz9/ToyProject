using UnityEngine;

public class WeaponLaser : WeaponBase
{
    [SerializeField] private float radius = 0.5f; //범위
    [SerializeField] private Transform muzzle;
    [SerializeField] private float range = 20f;
    [SerializeField] private LayerMask targetLayer;      // Enemy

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
        }

        // 확인용: Scene 창에 빨간 선 0.5초
        Debug.DrawRay(muzzle.position, muzzle.forward * range, Color.red, 0.5f);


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
