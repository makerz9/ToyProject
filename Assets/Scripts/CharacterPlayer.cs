using System;
using UnityEngine;
using System.Collections;

public class CharacterPlayer : CharacterBase
{
    public float MoveSpeed => moveSpeed;
    public GameManager GameManager => gameManager;

    [SerializeField] private EnemySpawner enemySpawner;
    public PlayerTableSO playerTable;

    [SerializeField] private GameObject ClearEff; 
    [SerializeField] private GameObject WarpEff;
    [SerializeField] private Material greySkyMat;        // GreySky 머티리얼
    [SerializeField] private float greyDuration = 0.4f;  // 회색에서 돌아오는 시간

    private static readonly int GreyID = Shader.PropertyToID("_GreyScaleAmount");

    public event Action<float, float> OnPlayerHpChanged;   // (현재 HP, 최대 HP)
    private Coroutine greyRoutine;

    protected override void OnEnable()
    {
        base.OnEnable();
        enemySpawner.OnStageCleared += HandleStageCleared;
    }
    protected override void OnDisable()
    {
        base.OnDisable();                                          // 부모 OnDisable도 실행
        enemySpawner.OnStageCleared -= HandleStageCleared;         // 이벤트 구독 해지
        //if (greySkyMat != null) greySkyMat.SetFloat(GreyID, 0f);   // 화면 회색 원래대로
    }


    protected override void Start()
    {
        base.Start();
        LoadData();
        if (greySkyMat != null) greySkyMat.SetFloat(GreyID, 0f);
    }

    void OnValidate() //이게뭐지
    {
        if (playerTable == null || id == 0) return;   // 아직 준비 안 됐으면 패스
        //greySkyMat.SetFloat("_GreyScaleAmount", 0f);
        LoadData();
    }

    void LoadData()
    {
        PlayerStat stat = playerTable.Get(id);
        if (stat == null) return;                      // 못 찾으면 멈춤 (NullReference 방지)
        Init(stat);
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);                 // 원래 피격 처리 (HP 감소, UI 갱신)

        HitGrey();
    }

    protected override void OnHpChanged()
    {
        UIManager.Instance?.UpdateHP(CurrentHp, MaxHp);
        OnPlayerHpChanged?.Invoke(CurrentHp, MaxHp);

    }

    public override void Die()
    {
        if (greyRoutine != null) StopCoroutine(greyRoutine);
        if (greySkyMat != null) greySkyMat.SetFloat(GreyID, 1f);   // 바로 회색

        UIManager.Instance?.OnGameOver(false);
        GameManager.Instance?.GameOverTime0();
        gameObject.SetActive(false);

    }

    public void WarpEffect()
    {
        WarpEff.SetActive(false);
        WarpEff.SetActive(true);
    }
    public void ClearEffect()
    {

        ClearEff.SetActive(false);
        ClearEff.SetActive(true);
    }

    private void HandleStageCleared(Vector3 pos) => ClearEffect();

    private void HitGrey()
    {
        if (greySkyMat == null) return;
        if (greyRoutine != null) StopCoroutine(greyRoutine);   // 연속으로 맞으면 처음부터 다시
        greyRoutine = StartCoroutine(GreyFadeRoutine());
    }

    private IEnumerator GreyFadeRoutine()
    {
        float timer = 0f;
        while (timer < greyDuration)
        {
            timer += Time.deltaTime;
            float t = timer / greyDuration;           // 0 → 1
            float grey = (1f - t) * (1f - t);         // 1 → 0 (처음 확 돌아오고 끝은 부드럽게)
            greySkyMat.SetFloat(GreyID, grey);
            yield return null;                        // 다음 프레임까지 대기
        }
        greySkyMat.SetFloat(GreyID, 0f);
        greyRoutine = null;
    }


}
