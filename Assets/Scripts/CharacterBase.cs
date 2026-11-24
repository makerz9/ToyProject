using UnityEngine;
using System.Collections.Generic;

public abstract class CharacterBase : MonoBehaviour, IDamageable
{
    [SerializeField] protected int id;
    [SerializeField] protected string characterName;
    [SerializeField] protected float maxHp;
    [SerializeField] protected float moveSpeed;

    protected float currentHp;

    public float MoveSpeed => moveSpeed;  
    public string CharacterName => characterName;  

    public float MaxHp
    {
        get
        {
            return maxHp;
        }

        private set
        {
            maxHp = value;
            //체력변경값
            //체력변경시 호출 ex.UI 등등
        }
    }

    public float CurrentHp
    {
        get
        {
            return currentHp;

        }

        private set
        {
            currentHp = Mathf.Clamp(value, 0, maxHp);
            currentHp = value;
            //체력변경값
            //체력변경시 호출 ex.UI 등등
        }
    }

    protected GameManager gameManager;

    private void Start()
    {
        GameObject findGo = GameObject.FindGameObjectWithTag("GameController");
        gameManager = findGo.GetComponent<GameManager>();
    }

    protected virtual void OnEnable()
    {
        
    }
    
    protected virtual void OnDisable()
    {
        
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            TakeDamage(10);
        }
    }

    //초기화
    protected virtual void Init(UnitStat stat)
    {
        characterName = stat.name;
        maxHp = stat.maxHp;
        moveSpeed = stat.moveSpeed;
        CurrentHp = MaxHp;
    }

    public virtual void TakeDamage(float damage)
    {
        if (currentHp <= 0) return;
        CurrentHp -= damage; //    public float CurrentHp => currentHp;
                             //    
        Debug.Log($"{characterName} 피격 {damage}, 남은 HP {currentHp}");

        if (CurrentHp <= 0)
            Die();
    }

    protected abstract void Die();
}
