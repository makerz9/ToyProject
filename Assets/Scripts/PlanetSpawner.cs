using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PlanetSpawner : MonoBehaviour
{   
    [SerializeField] private GameObject[] planetPrefabs;
    [SerializeField] private int minCount = 3;
    [SerializeField] private int maxCount = 8;
    [SerializeField] private Transform spawnCenter;
    [SerializeField] private float spawnRadius = 30f;
    [SerializeField] private float sampleMaxDistance = 5f;
    [SerializeField] private float minSpacing = 4f;
    [SerializeField] private int maxAttemptsPerPlanet = 20;
    [SerializeField] private bool spawnOnStart = true;

    private readonly List<GameObject> spawnedPlanets = new List<GameObject>();
    private readonly List<Vector3> spawnedPositions = new List<Vector3>();

    private void Start()
    {
        if (spawnOnStart)
        {
            SpawnRandomPlanets();
        }
    }

    [ContextMenu("Spawn Random Planets")]
    public void SpawnRandomPlanets()
    {
        if (planetPrefabs == null || planetPrefabs.Length == 0)
        {
            Debug.LogWarning("행성 프리팹이 할당되지 않았습니다.");
            return;
        }

        int targetCount = Random.Range(minCount, maxCount + 1);
        Vector3 center = spawnCenter != null ? spawnCenter.position : transform.position;

        for (int i = 0; i < targetCount; i++)
        {
            if (TryFindValidNavMeshPosition(center, out Vector3 navPos))
            {
                GameObject prefab = planetPrefabs[Random.Range(0, planetPrefabs.Length)];

                // Y축을 건드리지 않고 NavMesh 샘플링 좌표 그대로 생성
                Quaternion randomRot = Quaternion.Euler(
                    Random.Range(0f, 360f),
                    Random.Range(0f, 360f),
                    Random.Range(0f, 360f)
                );

                GameObject planet = Instantiate(prefab, navPos, randomRot, transform);
                spawnedPlanets.Add(planet);
                spawnedPositions.Add(navPos);
            }
            else
            {
                Debug.LogWarning($"{i + 1}번째 행성의 유효한 NavMesh 위치를 찾지 못해 건너뛰었습니다.");
            }
        }
    }

    public void ClearPlanets() ///$%^
    {
        for (int i = spawnedPlanets.Count - 1; i >= 0; i--)
        {
            if (spawnedPlanets[i] != null)
            {
                Destroy(spawnedPlanets[i]);
            }
        }
        spawnedPlanets.Clear();
        spawnedPositions.Clear();
    }

    private bool TryFindValidNavMeshPosition(Vector3 center, out Vector3 result)
    {
        for (int attempt = 0; attempt < maxAttemptsPerPlanet; attempt++)
        {
            Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
            Vector3 candidate = new Vector3(
                center.x + randomCircle.x,
                center.y,
                center.z + randomCircle.y
            );

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, sampleMaxDistance, NavMesh.AllAreas))
            {
                if (IsFarEnoughFromOthers(hit.position))
                {
                    result = hit.position;
                    return true;
                }
            }
        }

        result = Vector3.zero;
        return false;
    }

    private bool IsFarEnoughFromOthers(Vector3 pos)
    {
        float minSqr = minSpacing * minSpacing;
        for (int i = 0; i < spawnedPositions.Count; i++)
        {
            if ((spawnedPositions[i] - pos).sqrMagnitude < minSqr)
            {
                return false;
            }
        }
        return true;
    }
}