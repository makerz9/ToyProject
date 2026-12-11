using UnityEngine;

public class EnemySeeker : CharacterEnemy
{
    [Header("Ranged Attack")]
    public GameObject projectilePrefab; // 발사체 프리팹
    public Transform firePoint;         // 발사 위치

    protected override void Attack()
    {
        if (target == null || projectilePrefab == null) return;

        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position + Vector3.up;
        Vector3 direction = (target.position - spawnPos).normalized;
        //&*(
        //GameObject proj = Instantiate(projectilePrefab, spawnPos, Quaternion.LookRotation(direction));
        GameObject proj = PoolManager.Instance.Get(projectilePrefab, spawnPos, Quaternion.LookRotation(direction));
        
        proj.GetComponent<Projectile>()?.Init(damage); // 투사체 스크립트에 데미지 전달
    }
}
