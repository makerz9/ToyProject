using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class Enemy : MonoBehaviour
{
    public enum Status
    {
        Idle,
        Trace,
        Attack,
        Die,
    }

    public Transform target;
    public LayerMask targetLayer;
    public float traceDistance = 10f;
    public float AttackDistance = 1.5f;
    public float moveSpeed = 3.5f;


    public Collider enemyCollider;
    public Renderer enemyRenderer;
    public AudioClip hitClip;
    public AudioClip deathClip;

    public float startingHealth = 100f;
    public float Health { get; private set; }
    public bool IsDeath { get; private set; }

    private NavMeshAgent agent;
    private Animator enemyAnimator;
    private AudioSource enemyAudioSource;
    private Status currentStatus;

    public static readonly int IdHasTarget = Animator.StringToHash("HasTarget");
    public static readonly int IdDie = Animator.StringToHash("Die");

    public UnityEvent OnDead;

    public Status CurrentStatus
    {
        get => currentStatus;
        set
        {
            currentStatus = value;
            switch (currentStatus)
            {
                case Status.Idle:
                    enemyAnimator.SetBool(IdHasTarget, false);
                    agent.isStopped = true;
                    break;
                case Status.Trace:
                    enemyAnimator.SetBool(IdHasTarget, true);
                    agent.isStopped = false;
                    agent.speed = moveSpeed;
                    break;
                case Status.Attack:
                    enemyAnimator.SetBool(IdHasTarget, false);
                    agent.isStopped = true;
                    break;
                case Status.Die:
                    IsDeath = true;
                    enemyAnimator.SetBool(IdHasTarget, false);
                    agent.isStopped = true;
                    enemyCollider.enabled = false;
                    OnDead?.Invoke();
                    break;
            }
        }
    }

    private void Update()
    {
        switch (currentStatus)
        {
            case Status.Idle:
                UpdateIdle();
                break;
            case Status.Trace:
                UpdateTrace();
                break;
            case Status.Attack:
                UpdateAttack();
                break;
            case Status.Die:
                break;
        }
    }

    public void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyAnimator = GetComponent<Animator>();
        enemyAudioSource = GetComponent<AudioSource>();
    }

    public void OnEnable()
    {
        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 10f, NavMesh.AllAreas))
        {
            agent.Warp(hit.position);
        }

        enemyCollider.enabled = true;
        CurrentStatus = Status.Idle;
    }

    private void OnDisable()
    {
        if (agent.isOnNavMesh)
        {
            agent.ResetPath();
        }
    }

    private void UpdateAttack()
    {
        /*if(target == null || Vector3.Distance(transform.position, target.position) > AttackDistance)
        {
            CurrentStatus = Status.Trace;
            return;
        }

        if (Time.time >= lastAttackTime + AttakInterber)
        {
            lastAttackTime = Time.time;
            IDamageable damageable = target.GetComponent<IDamageable>();
            if(damageable != null)
            {
                var hitNormal = (transform.position - target.position).normalized;
                damageable.OnDamage(damage, target.position, hitNormal);
            }
        }*/
    }

    private void UpdateTrace()
    {
        if (target != null && Vector3.Distance(transform.position, target.position) < AttackDistance)
        {
            CurrentStatus = Status.Attack;
            return;
        }

        if (target == null && Vector3.Distance(transform.position, target.position) > traceDistance)
        {
            target = null;
            CurrentStatus = Status.Idle;
            return;
        }

        agent.SetDestination(target.position);
    }

    private void UpdateIdle()
    {
        if (target == null)
        {
            target = FindTarget(traceDistance);
        }
        if (target != null && Vector3.Distance(transform.position, target.position) < traceDistance)
        {
            CurrentStatus = Status.Trace;
        }
    }

    private Transform FindTarget(float radius)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius, targetLayer);

        Transform closet = null;
        float closetDistance = float.MaxValue;

        for (int i = 0; i < colliders.Length; i++)
        {
            float distance = Vector3.Distance(transform.position, colliders[i].transform.position);
            if (distance < closetDistance)
            {
                closetDistance = distance;
                closet = colliders[i].transform;
            }
        }
        return closet;
    }

    public void OnDamage(float damage, Vector3 hitpoint, Vector3 hitNormal)
    {
        if (IsDeath) return;

        Health -= damage;
        if (enemyAudioSource != null && hitClip != null)
        {
            enemyAudioSource.PlayOneShot(hitClip);
            // bloodEffect.transform.position = hitpoint;
            // bloodEffect.transform.forward = hitNormal;
            // bloodEffect.Play();
        }

        if (Health <= 0f)
        {
            Die();
        }

    }

    public void Die()
    {
        CurrentStatus = Status.Die;
        enemyAudioSource.PlayOneShot(deathClip);
    }

}