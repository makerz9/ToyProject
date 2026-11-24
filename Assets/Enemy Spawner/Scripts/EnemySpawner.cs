using UnityEngine;
using System.Collections.Generic;// 유니티 안에 있는 여러개의 배열을 다루는 시스템.
using System.Collections;
using Unity.VisualScripting;

public class EnemySpawner : MonoBehaviour
{
    public Enemy Enemy;
    public Enemy[] enemyPrefab;
    public Transform[] spawnPoints;

    public float spawnInterval = 1.5f;    // 스폰 주기

    public float returnDelay = 2f;  // 사망 후 풀로 돌아가는 대기 시간

    private readonly List<Enemy> enemies = new List<Enemy>();
    private readonly List<Enemy> enemyPool = new List<Enemy>();
    private int wave = 0;

    private void Update()
    {
        if (enemyPrefab == null || spawnPoints == null || spawnPoints.Length == 0)
        {
            return;
        }

        if (enemies.Count == 0)
        {
            SpawnWave();
        }
    }

    private void SpawnWave()
    {
        wave++;

        int count = Mathf.RoundToInt(wave * 10f);
        for (int i = 0; i < count; i++)
        {
            Enemy chosenPrefab = GetPrefabForWave();
            CreateEnemy(chosenPrefab);
        }
        // uiManager.SetwaveTaxt(wave, zombies.Count);
    }

    private Enemy GetPrefabForWave()
    {
        int maxIndex = Mathf.Min(enemyPrefab.Length, Mathf.Max(1, wave));
        int randomIndex = Random.Range(0, maxIndex);
        return enemyPrefab[randomIndex];
    }

    private void CreateEnemy(Enemy targetPrefab)
    {

        if (targetPrefab == null) return;

        Enemy enemy = PopFromPool(targetPrefab);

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

    private Enemy PopFromPool(Enemy targetPrefab)
    {
        // 풀에서 같은 프리팹 계열(이름이나 태그/원본 기준)의 대기 몬스터를 탐색
        for (int i = enemyPool.Count - 1; i >= 0; i--)
        {
            Enemy candidate = enemyPool[i];
            if (candidate != null && candidate.name.StartsWith(targetPrefab.name))
            {
                enemyPool.RemoveAt(i);
                return candidate;
            }
        }

        return null;
    }

    private void HandleEnemyDead(Enemy enemy)
    {
        if (enemy == null) return;

        enemies.Remove(enemy);
        StartCoroutine(CoReturnToPoolEnemy(enemy));
    }

    private IEnumerator CoReturnToPoolEnemy(Enemy enemy)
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
}