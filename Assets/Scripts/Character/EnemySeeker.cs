using UnityEngine;

public class EnemySeeker : CharacterEnemy
{
    [SerializeField] private Projectile bulletPrefab;   // EnemyBullet 프리팹
    [SerializeField] private Transform muzzle;

    protected override void Attack()
    {
        //muzzle.LookAt(target.position);
        muzzle.LookAt(target); //두개가 무슨차이지?

        Projectile p = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
        p.Init(Damage);
    }



}
