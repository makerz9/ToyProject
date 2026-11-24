using UnityEngine;

public class EnemyCrawler : CharacterEnemy
{
    protected override void Attack()
    {
        if (target == null) return;

        // 타겟에게 IDamageable 인터페이스가 있다면 데미지 전달
        IDamageable damageable = target.GetComponent<IDamageable>();
        if (damageable != null)
        {
            damageable.TakeDamage(damage);
        }
    }
}