using UnityEngine;
using System.Collections.Generic;// 유니티 안에 있는 여러개의 배열을 다루는 시스템.
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public StageManager stageManager;
    public GameManager gameManager;


    public CharacterEnemy[] enemyPrefab;
    public Transform[] spawnPoints;
    private int baseSpawnCount = 10;
    private int spawnCountIncreasePerStage = 10;
    public float spawnInterval = 1.5f;    // 스폰 주기
    public float returnDelay = 2f;  // 사망 후 풀로 돌아가는 대기 시간

    private readonly List<CharacterEnemy> enemies = new List<CharacterEnemy>();
    private readonly List<CharacterEnemy> enemyPool = new List<CharacterEnemy>();
    private int Stage = 0;

    private void Start()
    {
        if (enemyPrefab == null || spawnPoints == null || spawnPoints.Length == 0)
        {
            return;
        }

        if (enemies.Count == 0)
        {
            SpawnStage(baseSpawnCount);
        }
    }

    private void Update()
    {
        if (enemyPrefab == null || spawnPoints == null || spawnPoints.Length == 0)
        {
            return;
        }

        if (enemies.Count == 0)
        {
            SpawnStage(baseSpawnCount + spawnCountIncreasePerStage);
            Stage++;
        }
    }

    private void SpawnStage(int baseSpawnCount)
    {
        int count = Mathf.RoundToInt(baseSpawnCount);
        for (int i = 0; i < count; i++)
        {
            CharacterEnemy chosenPrefab = GetPrefabForWave();
            CreateEnemy(chosenPrefab);
        }
        // uiManager.SetwaveTaxt(Stage, Enemy.Count);
    }

    private CharacterEnemy GetPrefabForWave()
    {
        int randomIndex = Random.Range(0, enemyPrefab.Length);
        return enemyPrefab[randomIndex];
    }

    private void CreateEnemy(CharacterEnemy targetPrefab)
    {
        if (targetPrefab == null) return;

        CharacterEnemy enemy = PopFromPool(targetPrefab);

        if (enemy == null)
        {
            enemy = Instantiate(targetPrefab, transform);
            enemy.OnDead.AddListener(() => HandleEnemyDead(enemy));
        }

        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
        enemy.transform.position = point.position;
        enemy.gameObject.SetActive(true);

        if (!enemies.Contains(enemy))
        {
            enemies.Add(enemy);
        }
    }

    private CharacterEnemy PopFromPool(CharacterEnemy targetPrefab)
    {
        for (int i = enemyPool.Count - 1; i >= 0; i--)
        {
            CharacterEnemy candidate = enemyPool[i];
            if (candidate != null && candidate.name.StartsWith(targetPrefab.name))
            {
                enemyPool.RemoveAt(i);
                return candidate;
            }
        }
        return null;
    }

    private void HandleEnemyDead(CharacterEnemy enemy)
    {
        if (enemy == null) return;

        enemies.Remove(enemy);
        StartCoroutine(CoReturnToPoolEnemy(enemy));
    }

    private IEnumerator CoReturnToPoolEnemy(CharacterEnemy enemy)
    {
        yield return new WaitForSeconds(returnDelay);
        if (enemy != null)
        {
            enemy.gameObject.SetActive(false);
            if (!enemyPool.Contains(enemy))
            {
                enemyPool.Add(enemy);
            }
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
}