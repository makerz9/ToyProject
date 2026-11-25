using UnityEngine;

public class WeaponRange : WeaponBase
{
    [SerializeField] protected Projectile projectilePrefab;
    [SerializeField] protected Transform muzzle;

    protected override void Fire()
    {
        Projectile p = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
        p.Init(weaponDamage);

        Debug.Log($"총구 이름: {muzzle.name} / 총구 앞: {muzzle.forward} / 총알 앞: {p.transform.forward}");
        Debug.DrawRay(muzzle.position, muzzle.forward * 3f, Color.blue, 2f);   // 총구 앞방향을 Scene에 2초간 표시
    }
}
