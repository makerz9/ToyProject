using System;
using UnityEngine;

public class CharacterPlayer : CharacterBase
{
    public float MoveSpeed => moveSpeed;
    public GameManager GameManager => gameManager;

    
    public PlayerTableSO playerTable;

    [SerializeField] private GameObject ClearEff; 
    [SerializeField] private GameObject WarpEff; 

    protected override void Start()
    {
        base.Start();
        LoadData();
    }

    void OnValidate() //이게뭐지
    {
        if (playerTable == null || id == 0) return;   // 아직 준비 안 됐으면 패스
        LoadData();
    }

    void LoadData()
    {
        PlayerStat stat = playerTable.Get(id);
        if (stat == null) return;                      // 못 찾으면 멈춤 (NullReference 방지)
        Init(stat);
    }

    protected override void OnHpChanged()
    {
        UIManager.Instance?.UpdateHP(CurrentHp, MaxHp);
    }

    public override void Die()
    {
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
}
