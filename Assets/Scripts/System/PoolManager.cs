using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class PoolManager : MonoBehaviour
{
    // 싱글톤: 어디서든 PoolManager.Instance로 접근
    // { get; private set; } = 읽기는 누구나, 값 넣기는 이 클래스 안에서만
    public static PoolManager Instance { get; private set; }

    // 풀 보관함: [프리팹] → [그 프리팹 전용 풀]
    // readonly = 이 보관함 자체를 다른 걸로 바꾸지 못하게 (내용은 추가 가능)
    // new() = new Dictionary<...>()를 줄여 쓴 것
    readonly Dictionary<GameObject, ObjectPool<GameObject>> pools = new();

    void Awake() => Instance = this;

    // ───── 꺼내기 ─────
    public GameObject Get(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent = null)
    {
        // 보관함에서 이 프리팹의 풀을 찾아봄
        // 찾으면 → pool 변수에 담기고 true
        // 없으면 → false → ! 때문에 if 안으로 들어감
        if (!pools.TryGetValue(prefab, out var pool))
        {
            pool = CreatePool(prefab); // 이 프리팹 전용 풀을 새로 만들고
            pools.Add(prefab, pool); // 보관함에 등록 (다음부터는 찾아짐)
        }

        GameObject obj = pool.Get();  // 풀에서 하나 꺼냄 (없으면 createFunc로 새로 만듦)
        obj.transform.SetPositionAndRotation(pos, rot); // 위치, 회전 맞춤
        if (parent != null) obj.transform.SetParent(parent); // 부모를 넘겼으면 그 밑에 붙임 (레이저 빔 → 총구)


        ResetVisuals(obj); // 이전에 썼던 흔적 지우기
        return obj;  // 꺼낸 오브젝트 돌려줌
    }

    // 컴포넌트 타입으로 바로 받고 싶을 때 (예: Projectile)
    public T Get<T>(T prefab, Vector3 pos, Quaternion rot, Transform parent = null) where T : Component
        => Get(prefab.gameObject, pos, rot, parent).GetComponent<T>();

    // ───── 반납하기 ─────
    public void Release(GameObject obj, float delay = 0f)
    {
        if (!obj.TryGetComponent(out PooledObject po))
        {
            Debug.LogWarning($"{obj.name}은(는) 풀에서 나온 오브젝트가 아님");
            return;
        }

        if (delay > 0f) po.ReleaseAfter(delay);
        else po.Release();
    }

    // ───── 풀 만들기: 함수 4개 ─────
    ObjectPool<GameObject> CreatePool(GameObject prefab)
    {
        ObjectPool<GameObject> pool = null;
        pool = new ObjectPool<GameObject>(
            createFunc: () =>
            {
                GameObject obj = Instantiate(prefab, transform);
                obj.AddComponent<PooledObject>().Pool = pool;   // 돌아갈 풀 기억
                return obj;
            },
            actionOnGet: obj =>
            {
                obj.GetComponent<PooledObject>().OnGet();
                obj.SetActive(true);
            },
            actionOnRelease: obj =>
            {
                obj.SetActive(false);
                obj.transform.SetParent(transform);   // 총구에 붙어 있던 이펙트도 매니저 밑으로 회수
            },
            actionOnDestroy: obj => Destroy(obj),
            collectionCheck: true, defaultCapacity: 20, maxSize: 200);
        return pool;
    }

    // 재사용할 때 이전 흔적 지우기
    void ResetVisuals(GameObject obj)
    {
        foreach (var trail in obj.GetComponentsInChildren<TrailRenderer>())
            trail.Clear();

        foreach (var ps in obj.GetComponentsInChildren<ParticleSystem>())
        {
            ps.Clear();
            ps.Play();
        }
    }
}