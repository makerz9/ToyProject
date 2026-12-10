using UnityEngine;

public class EnemyCrawler : CharacterEnemy
{
    [SerializeField] private float hitRange = 2.5f;
    [SerializeField] private GameObject hitEffect;
    [SerializeField] private float hitEffectLifeTime = 0.5f;

    [SerializeField] private SfxType shootSfx = SfxType.None;
    [SerializeField] private SfxType hitSfx = SfxType.None;
    protected override void Attack()
    {
        if (target == null) return;

        // 때리는 순간 다시 거리 확인
        float dist = Vector3.Distance(transform.position, target.position);
        if (dist > hitRange) return;

        PlayShootSound();
        // 타겟에게 IDamageable 인터페이스가 있다면 데미지 전달
        IDamageable damageable = target.GetComponentInParent<IDamageable>();
        if (damageable != null)
        {
            damageable.TakeDamage(damage);
            SpawnHitEffect();
        }
            
    }

    private void SpawnHitEffect()
    {
        if (hitEffect == null) return;

        PlayHitSound();
        // 맞은 위치: 플레이어 콜라이더 표면 중 적과 가장 가까운 점
        Collider targetCol = target.GetComponent<Collider>();
        Vector3 hitPoint = targetCol != null
            ? targetCol.ClosestPoint(transform.position)
            : target.position;

        // 방향: 맞은 자리 → 적 쪽 (불꽃이 적 쪽으로 튐)
        Vector3 dir = (transform.position - hitPoint).normalized;
        if (dir == Vector3.zero) dir = -transform.forward;
        //&*(
        GameObject fx = Instantiate(hitEffect, hitPoint, Quaternion.LookRotation(dir));
        Destroy(fx, hitEffectLifeTime);///$%^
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
    protected virtual void OnDrawGizmosSelected()
    {
        // 추적 범위
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, traceDistance); //!@#

        // 공격 범위
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackDistance); //!@#

        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, hitRange);

        // 타겟까지 선 (Play 중에만)
        if (target != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, target.position); //!@#
        }
    }


}