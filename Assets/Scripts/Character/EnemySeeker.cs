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

        // 투사체 생성 및 방향 설정
        //GameObject proj = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        GameObject proj = Instantiate(projectilePrefab, spawnPos, Quaternion.LookRotation(direction));

        proj.GetComponent<Projectile>()?.Init(damage); // 투사체 스크립트에 데미지 전달
    }
}
