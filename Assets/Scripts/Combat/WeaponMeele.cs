using UnityEngine;

public class WeaponMeele : WeaponBase
{
    [SerializeField] protected GameObject MeleeWeapon;
    [SerializeField] private float range = 2f;
    [SerializeField] private LayerMask targetLayer;   // Inspector에서 Enemy 선택

    protected override void Fire()
    {
        //근접무기용
        Collider[] hits = Physics.OverlapSphere(transform.position, range, targetLayer);

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out IDamageable target))
                target.TakeDamage(weaponDamage);
        }


    }
}
