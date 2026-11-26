using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using System.Collections;                    // 
using System.Collections.Generic;

public abstract class CharacterEnemy : CharacterBase
{
    public enum States
    {
        ModifyMode,
        Idle,
        Trace,
        Attack,
        Die,
    }

    public EnemyTableSO enemyTable;
    [SerializeField] protected float damage;
    [SerializeField] private float attackInterval;

    public Transform target;
    public LayerMask targetLayer;
    public float traceDistance = 10f;
    public float attackDistance = 3f;
    protected float lastAttackTime;

    public Collider enemyCollider;
    public AudioClip hitClip;
    public AudioClip deathClip;

    protected NavMeshAgent agent;
    protected Animator enemyAnimator;
    protected AudioSource enemyAudioSource;

    public UnityEvent OnDead;

    public static readonly int IdHasTarget = Animator.StringToHash("HasTarget");
    public static readonly int IdAttack = Animator.StringToHash("Attack");
    public static readonly int IdDie = Animator.StringToHash("Die");


    //
    [SerializeField] private Color hitColor = Color.red;
    [SerializeField] private float hitFlashTime = 0.5f;

    private Renderer[] modelRenderers;
    private MaterialPropertyBlock mpb;
    private Coroutine flashRoutine;
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");   // URP Lit 색 이름

    private States currentStates;
    public States CurrentStates
    {
        get => currentStates;
        set
        {
            currentStates = value;
            switch (currentStates)
            {
                case States.ModifyMode:
                    enemyAnimator.speed = 0f;
                    enemyAnimator.SetBool(IdHasTarget, false);
                    enemyAnimator.SetBool(IdAttack, false);
                    agent.isStopped = true;
                    break;
                case States.Idle:
                    enemyAnimator.speed = 1f;
                    enemyAnimator.SetBool(IdHasTarget, false);
                    agent.isStopped = true;
                    break;
                case States.Trace:
                    enemyAnimator.speed = 1f;
                    enemyAnimator.SetBool(IdHasTarget, true);
                    agent.isStopped = false;
                    agent.speed = moveSpeed;
                    break;
                case States.Attack:
                    enemyAnimator.speed = 1f;
                    enemyAnimator.SetBool(IdHasTarget, false);
                    agent.isStopped = true;
                    break;
                case States.Die:
                    enemyAnimator.speed = 1f;
                    enemyAnimator.SetTrigger(IdDie);
                    enemyAnimator.SetBool(IdHasTarget, false);
                    agent.isStopped = true;
                    if (enemyCollider != null) enemyCollider.enabled = false;
                    OnDead?.Invoke();
                    break;
            }
        }
    }

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyAnimator = GetComponent<Animator>();
        enemyAudioSource = GetComponent<AudioSource>();

        var list = new List<Renderer>();
        foreach (var r in GetComponentsInChildren<Renderer>())
            if (!(r is ParticleSystemRenderer)) list.Add(r);
        modelRenderers = list.ToArray();
        mpb = new MaterialPropertyBlock();

        Debug.Log($"[{name}] 모델 렌더러 {modelRenderers.Length}개");
    }

    protected override void Start()
    {
        base.Start();
        LoadData();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 10f, NavMesh.AllAreas))
        {
            agent.Warp(hit.position);
        }
        if (enemyCollider != null) enemyCollider.enabled = true;

        CurrentHp = MaxHp;
        CurrentStates = States.Idle;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            ClearFlash();
        }

        if (agent != null && agent.isOnNavMesh)
        {
            agent.ResetPath();
        }
    }

    private void LoadData()
    {
        if (enemyTable == null || id == 0) return;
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
        switch (currentStates)
        {
            case States.ModifyMode:
                ModifyMode();
                break;
            case States.Idle:
                UpdateIdle();
                break;
            case States.Trace:
                UpdateTrace();
                break;
            case States.Attack:
                UpdateAttack();
                break;
            case States.Die:
                break;
        }
    }

    private void ModifyMode()
    {
        if (agent != null && agent.isOnNavMesh)
        {
            CurrentStates = States.ModifyMode;
            agent.velocity = Vector3.zero;
        }
    }

    public override void TakeDamage(float damage)
    {
        if (currentStates == States.Die) return;

        base.TakeDamage(damage);

        if (currentHp <= 0) return;                         // 죽었으면 끝

        // 사운드: 있을 때만
        if (enemyAudioSource != null && hitClip != null)
            enemyAudioSource.PlayOneShot(hitClip);

        // 빨개짐: 사운드와 상관없이 항상
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(HitFlash());
    }


    private IEnumerator HitFlash()
    {
        Debug.Log($"[{name}] 빨개짐 시작");
        foreach (var r in modelRenderers)
        {
            r.GetPropertyBlock(mpb);
            mpb.SetColor(BaseColorId, hitColor);
            r.SetPropertyBlock(mpb);
        }

        yield return new WaitForSeconds(hitFlashTime);       // 0.5초 대기

        ClearFlash();
    }

    private void ClearFlash()
    {
        foreach (var r in modelRenderers)
            r.SetPropertyBlock(null);              // 덮어쓴 거 지우기 → 원래 색
        flashRoutine = null;
    }


    protected virtual void UpdateIdle()
    {
        if (target == null) target = FindTarget(traceDistance);

        if (target != null && Vector3.Distance(transform.position, target.position) <= traceDistance)
        {
            CurrentStates = States.Trace;
        }
    }

    protected virtual void UpdateTrace()
    {
        if (target == null || Vector3.Distance(transform.position, target.position) > traceDistance)
        {
            target = null;
            CurrentStates = States.Idle;
            return;
        }

        agent.SetDestination(target.position);

        if (Vector3.Distance(transform.position, target.position) <= attackDistance)
        {
            CurrentStates = States.Attack;
        }
    }

    protected virtual void UpdateAttack()
    {
        if (target == null || Vector3.Distance(transform.position, target.position) > attackDistance)
        {
            enemyAnimator.SetBool(IdAttack, false);
            CurrentStates = States.Trace;
            return;
        }

        Vector3 dir = (target.position - transform.position).normalized;
        dir.y = 0;

        if (dir != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(dir);
        }

        if (Time.time >= lastAttackTime + attackInterval)
        {
            lastAttackTime = Time.time;
            enemyAnimator.SetBool(IdAttack, true);
        }
    }

    protected Transform FindTarget(float radius)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius, targetLayer);
        Transform closest = null;
        float closestDistance = float.MaxValue;

        for (int i = 0; i < colliders.Length; i++)
        {
            float distance = Vector3.Distance(transform.position, colliders[i].transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = colliders[i].transform;
            }
        }
        return closest;
    }



    public override void Die()
    {
        if (currentStates == States.Die) return;

        CurrentStates = States.Die;
        if (enemyAudioSource != null && deathClip != null)
        {
            enemyAudioSource.PlayOneShot(deathClip);
        }
    }
    protected abstract void Attack();

    public virtual void OnAnimationAttack()
    {
        if (currentStates == States.Die) return;
        Attack();
    }



    public virtual void OnAnimationAttackEnd()
    {
        enemyAnimator.SetBool(IdAttack, false);
    }
}