using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private Image hpBar;
    [SerializeField] private Image hpDelayBar;          // 뒤따라가는 바
    [SerializeField] private TMP_Text hpText;

    private float delayWait = 0.25f;   // 기다리는 시간
    private float delayFollow = 0.25f; // 따라가는 시간

    private Coroutine delayRoutine;

    [SerializeField] private GameObject uiModifyMode;
    [SerializeField] private GameObject uiSelectedItemDescription;

    [SerializeField] private EnemySpawner enemySpawner;

    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private GameObject uiMouseOverItemDescription;
    [SerializeField] private TMP_Text mouseOverIconText;
    [SerializeField] private TMP_Text mouseOverActionText;

    [SerializeField] private Inventory3DSlot[] inventorySlots;
    [SerializeField] private RectTransform[] inventoryAreas;

    public Inventory3DSlot[] InventorySlots => inventorySlots;

    [Header("GameOver")]
    [SerializeField] private CanvasGroup gameOverUI;
    [SerializeField] private CanvasGroup hpUI;
    [SerializeField] private CanvasGroup fadeUI;
    [SerializeField] private Button restartBTN;
    [SerializeField] private Image titleImage;
    [SerializeField] private TMP_Text titleText;

    private void OnEnable()
    {
        enemySpawner.OnAllStagesCleared += HandleAllCleared;
        player.OnPlayerHpChanged += HandleHpChanged;
    } 
    private void OnDisable()
    {
        enemySpawner.OnAllStagesCleared -= HandleAllCleared;
        player.OnPlayerHpChanged -= HandleHpChanged;
    }

    [SerializeField] private CharacterPlayer player;
    [SerializeField] private GameObject lowHp;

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
        StartCoroutine(Fade(fadeUI, 1f, 0f, 4f));   // 1 → 0, 2초
        gameOverUI.gameObject.SetActive(false);
        restartBTN.onClick.AddListener(() => OnGameRestart());
    }



    public void UpdateHP(float current, float max)
    {
        hpText.text = $"{current}/{max}";
        float target = current / max;

        if (hpBar != null)
            hpBar.fillAmount = target;                  // 앞 바: 즉시

        if (hpDelayBar == null) return;

        // 회복이거나 처음 세팅이면 뒤 바도 즉시 맞춤
        if (target >= hpDelayBar.fillAmount)
        {
            hpDelayBar.fillAmount = target;
            return;
        }

        // 맞았으면: 이전 따라가기 멈추고 새로 시작
        if (delayRoutine != null) StopCoroutine(delayRoutine);
        delayRoutine = StartCoroutine(FollowDelayBar(target));
    }

    private IEnumerator FollowDelayBar(float target)
    {
        yield return new WaitForSeconds(delayWait);       // 0.25초 대기

        float start = hpDelayBar.fillAmount;
        float t = 0f;
        while (t < delayFollow)
        {
            t += Time.deltaTime;
            hpDelayBar.fillAmount = Mathf.Lerp(start, target, t / delayFollow);
            yield return null;
        }
        hpDelayBar.fillAmount = target;
        delayRoutine = null;
    }

    public void SetModifyActive(bool active)
    {
        uiModifyMode.SetActive(active);
    }

    public void SetItemDiscription(bool active, string name = null, string attackType = null, string damage = null)
    {
        uiSelectedItemDescription.SetActive(active);
        descriptionText.text = $"Name: {name}\nType: {attackType}\nDamage: {damage}";
    }
    
    public void SetMouseOverDiscription(bool active, string iconText = null, string actionText = null)
    {
        uiMouseOverItemDescription.SetActive(active);
        if(active)
        {
            mouseOverIconText.text = iconText;
            mouseOverActionText.text = actionText;
        }
    }

    public void SetMouseOverPos(float posX = 0, float posY = 0)
    {
        SetMouseOverPos(new Vector3(posX, posY, 0f));
    }

    public void SetMouseOverPos(Vector3 position)
    {
        if(uiMouseOverItemDescription.activeSelf)
        {
            uiMouseOverItemDescription.transform.position = position;
        }
    }

    public Inventory3DSlot GetInventorySlot(Vector2 mousePosition)
    {
        foreach (Inventory3DSlot slot in inventorySlots)
        {
            if (slot.Contains(mousePosition))
            {
                return slot;
            }
        }

        return null;
    }

    public bool IsPointerOverInventory(Vector2 mousePosition)
    {
        foreach (RectTransform inventoryArea in inventoryAreas)
        {
            Canvas canvas = inventoryArea.GetComponentInParent<Canvas>();

            Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

            if (RectTransformUtility.RectangleContainsScreenPoint(inventoryArea, mousePosition, uiCamera))
            {
                return true;
            }
        }

        return false;
    }

    public void OnGameOver(bool isClear)
    {
        if(isClear)
        {
            titleImage.color = Color.green;
            titleText.text = "GAMECLEAR";
        }
        gameOverUI.gameObject.SetActive(true);
        StartCoroutine(Fade(gameOverUI, 0f, 1f, 4f));   // 0 → 1, 2초
        StartCoroutine(Fade(hpUI, 1f, 0f, 3f)); // 1 → 0, 1초
    }

    public void OnGameRestart()
    {
        restartBTN.interactable = false;
        StartCoroutine(Fade(fadeUI, 0f, 1f, 2f));   // 0 → 1, 2초
        StartCoroutine(GORestart());   // 0 → 1, 2초
    }

    private IEnumerator GORestart()
    {
        yield return new WaitForSecondsRealtime(3f);
        Time.timeScale = 1;                     // 멈춘 상태 풀기 (중요!)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);   // 지금 씬 다시 로드
    }

    private IEnumerator Fade(CanvasGroup cg, float from, float to, float duration)
    {
        float t = 0f;
        cg.alpha = from;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;                         // 게임 멈춰도 진행되게
            cg.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;                        // 다음 프레임까지 대기
        }

        cg.alpha = to;                                // 끝 값을 정확히 맞춤
        cg.blocksRaycasts = to > 0f;                  // 안 보이면 클릭도 막지 않게
    }

    private void HandleAllCleared() => OnGameOver(true);    // 방송 모양(매개변수 없음)에 맞춘 연결용 함수

    private void HandleHpChanged(float hp, float maxHp)
    {
        UpdateHP(hp, maxHp);
        lowHp.SetActive(hp > 0 && hp <= maxHp * 0.2f);   // 0보다 크고 20% 이하일 때만 켬
    }

    
}
