using UnityEngine;

public class WeaponRange : WeaponBase
{
    [SerializeField] protected Projectile projectilePrefab;
    [SerializeField] protected Transform muzzle;
    [SerializeField] private ParticleSystem muzzleFX;     // 자식 이펙트 연결
    [SerializeField] private LightFlash muzzleLight;

    protected override void Fire()
    {
        //&*(
        //Projectile p = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
        Projectile p = PoolManager.Instance.Get(projectilePrefab, muzzle.position, muzzle.rotation);
        p.Init(weaponDamage);

        if (muzzleFX != null)
        {
            // 이전 이펙트가 남아 있어도 처음부터 다시 터지게
            muzzleFX.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            muzzleFX.Play();
        }
        if (muzzleLight != null) muzzleLight.Flash();

        //Debug.Log($"총구 이름: {muzzle.name} / 총구 앞: {muzzle.forward} / 총알 앞: {p.transform.forward}");
        Debug.DrawRay(muzzle.position, muzzle.forward * 3f, Color.blue, 2f);   // 총구 앞방향을 Scene에 2초간 표시
    }
}
