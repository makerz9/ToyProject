using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    [Serializable]
    public class StageSpawnConfig
    {
        public Transform spawnCenter;          // 해당 스테이지 NavMesh 스폰 중심
        public float spawnRadius = 15f;        // 스폰 반경
        public int spawnCount = 5;             // 해당 스테이지 소환 수
        public int requiredKillCount = 1;      // 클리어/포탈 오픈에 필요한 처치 수
        public CharacterEnemy[] stagePrefabs;  // 비워두면 기본 enemyPrefab 사용
    }

    public GameManager gameManager;
    public CharacterEnemy[] enemyPrefab;

    [Header("스테이지별 NavMesh 스폰 설정")]
    [SerializeField] private StageSpawnConfig[] stageConfigs;
    [SerializeField] private float sampleMaxDistance = 5f;
    [SerializeField] private int sampleAttempts = 10;

    public float spawnInterval = 1.5f;
    public float returnDelay = 2f;
    public GameObject portal;

    private readonly List<CharacterEnemy> enemies = new List<CharacterEnemy>();
    //private readonly List<CharacterEnemy> enemyPool = new List<CharacterEnemy>();
    // 프리팹 → 그 프리팹 전용 풀

    private int currentStageIndex = 0;
    private int deadCount = 0;
    private Vector3 lastDeadPosition;
    private bool hasDeadPosition = false;
    private bool isPortalOpened = false;
    private StagePortal stagePortal;

    [SerializeField] private SfxType clearSfx = SfxType.None;

    [SerializeField] private CharacterPlayer playerobj;

    private readonly HashSet<CharacterEnemy> registered = new();

    //===========================================
    public event Action<Vector3> OnStageCleared;   // 스테이지 클리어 (포탈 위치 전달)
    public event Action OnAllStagesCleared;        // 전체 클리어

    public IReadOnlyList<CharacterEnemy> Enemies => enemies; //적 목록을 밖에서 읽을 수만

    private void Start()
    {
        BeginStage(0);
        stagePortal = portal.GetComponent<StagePortal>();
    }

    private void Update()
    {
        StageSpawnConfig config = GetCurrentStageConfig();
        int targetKills = (config != null && config.requiredKillCount > 0) ? config.requiredKillCount : 1;

        if (!isPortalOpened && deadCount >= targetKills && enemies.Count == 0)
        {
            isPortalOpened = true;
            Debug.Log($"스테이지 {++currentStageIndex} 클리어! 포탈 오픈");

            if (portal != null)
            {
                Vector3 rawPos = hasDeadPosition ? lastDeadPosition : GetCurrentSpawnCenter();
                Vector3 spawnPos = rawPos;

                if (NavMesh.SamplePosition(rawPos, out NavMeshHit hit, sampleMaxDistance, NavMesh.AllAreas))
                {
                    spawnPos = hit.position;
                }
                
                if(stagePortal.StageCount == currentStageIndex)
                {
                    //UIManager.Instance?.OnGameOver(true);
                    //GameManager.Instance?.GameOverTime0();
                    OnAllStagesCleared?.Invoke(); //방송
                    return;
                }

                //GameManager.Instance.StageClear(spawnPos);
                portal.transform.position = spawnPos;
                portal.SetActive(true);
                PlayClearSound();
                //OnClear();
                OnStageCleared?.Invoke(spawnPos); //방송
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha1)) OnEndGame();

    }

    public void BeginStage(int stageIndex)
    {
        currentStageIndex = stageIndex;
        deadCount = 0;
        hasDeadPosition = false;
        isPortalOpened = false;

        if (portal != null)
        {
            portal.SetActive(false);
        }

        ClearActiveEnemiesForStageTransition();

        StageSpawnConfig config = GetCurrentStageConfig();
        int countToSpawn = config != null ? config.spawnCount : 5;
        SpawnStage(countToSpawn);
    }

    // ClearActiveEnemiesForStageTransition 전체
    private void ClearActiveEnemiesForStageTransition()
    {
        // ClearActiveEnemiesForStageTransition 안
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            CharacterEnemy enemy = enemies[i];
            enemies.RemoveAt(i);
            if (enemy != null) PoolManager.Instance.Release(enemy.gameObject);
        }
    }

    private StageSpawnConfig GetCurrentStageConfig()
    {
        if (stageConfigs == null || stageConfigs.Length == 0) return null;
        if (currentStageIndex < 0 || currentStageIndex >= stageConfigs.Length) return null;
        return stageConfigs[currentStageIndex];
    }

    private Vector3 GetCurrentSpawnCenter()
    {
        StageSpawnConfig config = GetCurrentStageConfig();
        if (config != null && config.spawnCenter != null)
        {
            return config.spawnCenter.position;
        }
        return transform.position;
    }

    private float GetCurrentSpawnRadius()
    {
        StageSpawnConfig config = GetCurrentStageConfig();
        return config != null ? config.spawnRadius : 15f;
    }

    private CharacterEnemy[] GetCurrentStagePrefabs()
    {
        StageSpawnConfig config = GetCurrentStageConfig();
        if (config != null && config.stagePrefabs != null && config.stagePrefabs.Length > 0)
        {
            return config.stagePrefabs;
        }
        return enemyPrefab;
    }

    private void SpawnStage(int count)
    {
        CharacterEnemy[] activePrefabs = GetCurrentStagePrefabs();
        if (activePrefabs == null || activePrefabs.Length == 0) return;

        while(enemies.Count < count)
        {
            CharacterEnemy chosenPrefab = activePrefabs[UnityEngine.Random.Range(0, activePrefabs.Length)];
            CreateEnemy(chosenPrefab);
        }
    }

    private void CreateEnemy(CharacterEnemy targetPrefab)
    {
        if (targetPrefab == null) return;

        Vector3 center = GetCurrentSpawnCenter();
        float radius = GetCurrentSpawnRadius();

        if (!TryFindNavMeshPosition(center, radius, out Vector3 navPos))
        {
            Debug.LogWarning($"[Stage {currentStageIndex + 1}] {targetPrefab.name}의 NavMesh 위치를 찾지 못했습니다.");
            return;
        }

        CharacterEnemy enemy = PoolManager.Instance.Get(targetPrefab, navPos, Quaternion.identity);

        if (registered.Add(enemy))                                   // 처음 보는 적이면 true
            enemy.OnDead.AddListener(() => HandleEnemyDead(enemy));  // → 이벤트 연결은 딱 한 번

        NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
        if (agent != null && agent.isOnNavMesh)
        {
            agent.Warp(navPos);
        }

        if (!enemies.Contains(enemy))
        {
            enemies.Add(enemy);
        }
    }

    private bool TryFindNavMeshPosition(Vector3 center, float radius, out Vector3 result)
    {
        for (int i = 0; i < sampleAttempts; i++)
        {
            Vector2 randomCircle = UnityEngine.Random.insideUnitCircle * radius;
            Vector3 candidate = new Vector3(
                center.x + randomCircle.x,
                center.y,
                center.z + randomCircle.y
            );

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, sampleMaxDistance, NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
        }

        result = Vector3.zero;
        return false;
    }



    private void HandleEnemyDead(CharacterEnemy enemy)
    {
        if (enemy == null) return;

        lastDeadPosition = enemy.transform.position;
        hasDeadPosition = true;


        enemies.Remove(enemy);
        deadCount++;
        HitStop.Instance?.Stop(0.075f);
        CameraPunch.Instance?.Punch();
        StartCoroutine(CoReturnToPoolEnemy(enemy));
    }

    private IEnumerator CoReturnToPoolEnemy(CharacterEnemy enemy)
    {
        yield return new WaitForSeconds(returnDelay);
        if (enemy != null)
        {
            PoolManager.Instance.Release(enemy.gameObject);
        }
    }

    public void OnEndGame()
    {
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if (enemies[i] != null)
            {
                enemies[i].Die();
            }
        }
    }

    public void SetEnemiesModifyMode(bool isModify)
    {
        foreach (var enemy in enemies)
        {
            if (enemy != null && enemy.CurrentStates != CharacterEnemy.States.Die)
            {
                enemy.CurrentStates = isModify ? CharacterEnemy.States.ModifyMode : CharacterEnemy.States.Idle;
            }
        }
    }

    
    private void PlayClearSound()
    {
        if (clearSfx == SfxType.None) return;                  // 설정 안 했으면 무시
        SoundManager.Instance.PlaySFX(clearSfx);
    }

    private void OnClear()
    {
        playerobj.ClearEffect();
    }

}