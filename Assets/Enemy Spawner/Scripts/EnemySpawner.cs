using UnityEngine;
using System.Collections.Generic;// 유니티 안에 있는 여러개의 배열을 다루는 시스템.
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public Enemy enemyPrefab;
    public Transform[] spawnPoints;

    public float spawnInterval = 1.5f;    // 스폰 주기

    public float returnDelay = 2f;  // 사망 후 풀로 돌아가는 대기 시간

    private readonly List<Enemy> enemies = new List<Enemy>();
    private readonly List<Enemy> enemyPool = new List<Enemy>();
    
    private float spawnTimer;

    private int wave = 0;

    private void Update()
    {
        if(enemies.Count == 0)
        {
            SpawnWave();
        }
    }

    private void SpawnWave()
    {
        wave++;

        int count = Mathf.RoundToInt(wave * 1.5f);
        for (int i = 0; i < count; i++)
        {
            
            CreateEnemy();
            Debug.Log("rr");
        }
        // uiManager.SetwaveTaxt(wave, zombies.Count);
    }
    
    private void CreateEnemy()
    {
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];

        Enemy enemy;

        if(enemyPool.Count == 0)
        {
            enemy = Instantiate(enemyPrefab);
            enemy.gameObject.SetActive(false);
            enemyPool.Add(enemy);

            enemy.OnDead.AddListener(() => enemies.Remove(enemy));
            enemy.OnDead.AddListener(() => StartCoroutine(CoReturnToPoolEnemy(enemy)));
        }        
    }

    private IEnumerator CoReturnToPoolEnemy(Enemy enemy)
    {
        yield return new WaitForSeconds(5f);
        enemy.gameObject.SetActive(false);
        enemyPool.Add(enemy);
    }

    public void OnEndGame()
    {
        for (int i = enemies.Count -1; i >= 0; i--)
        {
            enemies[i].Die();
        }
    }
}