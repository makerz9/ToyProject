using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    private bool isModifyMode;
    public bool IsModifyMode
    {
        get => isModifyMode;
        private set
        {
            isModifyMode = value;
            if(isModifyMode)
            {
                Time.timeScale = 0f;
                PlaySound();
            }
            else
            {
                Time.timeScale = 1f;
                PlaySound();
            }
        }
    }
    [SerializeField] private EnemySpawner enemySpawner;
    private EquipmentSpawner equipmentSpawner;
    private Transform playerTransform;  // 플레이어 주면 아이템 생성을 위한 임시변수.

    private List<GameObject> itemList;


    [SerializeField] private AudioClip stageBgm;
    [SerializeField] private SfxType soundSfx = SfxType.None;

    [SerializeField] private GameObject buildinfo;
    private void OnEnable()
    {
        enemySpawner.OnStageCleared += StageClear;          // StageClear(Vector3)와 모양이 같아서 바로 연결
        enemySpawner.OnAllStagesCleared += GameOverTime0;
    }

    private void OnDisable()
    {
        enemySpawner.OnStageCleared -= StageClear;
        enemySpawner.OnAllStagesCleared -= GameOverTime0;
    }


    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    


    private void Start()
    {
        equipmentSpawner = GetComponent<EquipmentSpawner>();

        GameObject findGo = GameObject.FindGameObjectWithTag("Player");
        playerTransform = findGo.transform;

        itemList = new List<GameObject>();
        buildinfo.SetActive(true);
        SoundManager.Instance.PlayBGM(stageBgm);
    }

    private void Update() // 아이템 생성 테스트용
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            StageClear(playerTransform.position);
        }
    }

    public void SetModifyMode(bool modifyMode)
    {
        IsModifyMode = modifyMode;
        UIManager.Instance.SetModifyActive(IsModifyMode);
        if (enemySpawner != null)
        {
            enemySpawner.SetEnemiesModifyMode(IsModifyMode);
        }
        buildinfo.SetActive(false);
    }

    public void StageClear(Vector3 pos)
    {
        Vector3 createPosition = pos;
        createPosition.x += Random.Range(-2, 2);
        createPosition.z += Random.Range(-2, 2);
        itemList.Add(equipmentSpawner.CreateEquipment(createPosition));
    }

    public void StageChange()
    {
        MapItemsClear();
    }

    public void AddMapItems(GameObject gameObject)
    {
        itemList.Add(gameObject);
    }

    public void RemoveMapItems(GameObject gameObject)
    {
        itemList.Remove(gameObject);
    }

    public void MapItemsClear()
    {
        foreach (var item in itemList)
        {
            Destroy(item.gameObject);
        }

        itemList.Clear();
    }

    public void SetEnemySpawnerBeginStage(int stageIndex)
    {
        enemySpawner.BeginStage(stageIndex);
    }
    
    private void PlaySound()
    {
        if (soundSfx == SfxType.None) return;                  // 설정 안 했으면 무시
        SoundManager.Instance.PlaySFX(soundSfx);
    }

    public void GameOverTime0()
    {
        StartCoroutine(SlowToStop(4f));
    }

    private IEnumerator SlowToStop(float duration)
    {
        float t = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;                           //  timeScale이 줄어도 실제 시간으로 셈
            Time.timeScale = Mathf.Lerp(1f, 0f, t / duration);
            yield return null;                          // 다음 프레임까지 쉬기
        }

        Time.timeScale = 0f;
    }
}
