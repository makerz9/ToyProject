using System;
using UnityEngine;

public abstract class CharacterEnemy : CharacterBase
{
    public EnemyTableSO enemyTable;

    [SerializeField] private float damage;
    [SerializeField] private float attackInterval;

    public Transform target;                            // 플레이어
    [SerializeField] private float attackRange = 10f;

    private float attackTimer;

    //추가스탯
    public float Damage => damage;
    public float AttackInterval => attackInterval;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        LoadData();
    }

    void OnValidate()
    {
        if (enemyTable == null || id == 0) return;
        LoadData();
    }

    // Update is called once per frame
    private void LoadData()
    {
        EnemyStat stat = enemyTable.Get(id);
        if (stat == null) return;
        Init(stat);
    }

    protected override void Init(UnitStat stat)
    {
        base.Init(stat);

        EnemyStat e = (EnemyStat)stat;
        damage = e.damage;
        attackInterval = e.attackInterval;

    }

    private void Update()
    {
        if (target == null) return;

        attackTimer += Time.deltaTime;

        float dist = Vector3.Distance(transform.position, target.position);
        if(dist <= attackRange && attackTimer >= 0)
        {
            attackTimer = 0f;
            Attack();
        }
    }

    //private void 공격 범위 내로 플레이어가 들어온경우()
    //{
    //  Attack();
    //}

    protected abstract void Attack();

    protected override void Die()
    {
        gameObject.SetActive(false);
    }

}
