using System;
using UnityEngine;
using UnityEngine.InputSystem;   // 맨 위에 추가

public class StagePortal : MonoBehaviour
{
    [Header("스테이지 오브젝트 목록 (3개 이상 자유롭게 추가)")]
    [SerializeField] private GameObject[] stageObjects;

    [Header("플레이어 이동 설정 (선택)")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform[] stageSpawnPoints; // 각 스테이지 시작 위치(선택)

    [Header("연동 매니저 (선택)")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private EnemySpawner enemySpawner;

    public int StageCount => stageObjects.Length;

    public event Action<int> OnStageChanged; // 다음 스테이지 인덱스 전달

    private int currentStageIndex = 0;
    private bool isPlayerOnPortal = false;
    private bool isAllCleared = false;
    [SerializeField] private SfxType portalSfx = SfxType.None;
    [SerializeField] private CharacterPlayer playerobj;

    private InputAction interactAction;

    private void Awake()
    {
        interactAction = InputSystem.actions.FindAction("Interact");
    }

    private void Start()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
            }
        }

        ApplyStageVisibility();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerOnPortal = true;
            Debug.Log($"포탈 탑승 [현재 스테이지: {currentStageIndex + 1}] - E 키로 다음 스테이지 이동");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerOnPortal = false;
        }
    }

    private void Update()
    {
        if (!isPlayerOnPortal || isAllCleared) return;

        //if (Input.GetKeyDown(KeyCode.E)) //상호작용 (잘못된 위치?)
        if(interactAction.WasPressedThisFrame())
        {
            MoveToNextStage();

        }
    }

    public void MoveToNextStage()
    {
        if (stageObjects == null || stageObjects.Length == 0 || isAllCleared) return;
        PlayPortalSound();
        OnWarp();
        // 현재 스테이지 오브젝트 비활성화
        if (currentStageIndex < stageObjects.Length && stageObjects[currentStageIndex] != null)
        {
            stageObjects[currentStageIndex].SetActive(false);
        }

        currentStageIndex++;

        // 모든 스테이지를 다 클리어한 경우
        if (currentStageIndex >= stageObjects.Length)
        {
            isAllCleared = true;
            Debug.Log("모든 스테이지 클리어!");
            gameObject.SetActive(false);
            return;
        }

        // 다음 스테이지 오브젝트 활성화
        if (stageObjects[currentStageIndex] != null)
        {
            stageObjects[currentStageIndex].SetActive(true);
            if (enemySpawner != null)
            {
                enemySpawner.BeginStage(currentStageIndex);
            }
        }

        // 플레이어 시작 위치 이동(설정된 경우)
        if (playerTransform != null && stageSpawnPoints != null && currentStageIndex < stageSpawnPoints.Length && stageSpawnPoints[currentStageIndex] != null)
        {
            playerTransform.position = stageSpawnPoints[currentStageIndex].position;
        }

        // 기존 맵 아이템 정리 및 스포너/게임매니저 연동
        if (gameManager != null)
        {
            gameManager.StageChange();
        }

        OnStageChanged?.Invoke(currentStageIndex);

        // 포탈은 다음 클리어 때 다시 열릴 수 있도록 숨김
        isPlayerOnPortal = false;
        gameObject.SetActive(false);

        GameManager.Instance.SetEnemySpawnerBeginStage(currentStageIndex);
    }

    private void ApplyStageVisibility()
    {
        if (stageObjects == null) return;

        for (int i = 0; i < stageObjects.Length; i++)
        {
            if (stageObjects[i] != null)
            {
                stageObjects[i].SetActive(i == currentStageIndex);
            }
        }
    }

    private void PlayPortalSound()
    {
        if (portalSfx == SfxType.None) return;                  // 설정 안 했으면 무시
        SoundManager.Instance.PlaySFX(portalSfx);
    }

    private void OnWarp()
    {
        playerobj.WarpEffect();
    }

}