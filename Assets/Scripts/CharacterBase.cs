using UnityEngine;

public abstract class CharacterBase : MonoBehaviour, IDamageable
{
    [SerializeField] protected int id;
    [SerializeField] protected string characterName;
    [SerializeField] protected float maxHp;
    [SerializeField] protected float moveSpeed;
    [SerializeField] protected GameObject dieEffect;
    [SerializeField] protected float dieEffectLifeTime = 2f;
    [SerializeField] private SfxType dieSfx = SfxType.None;
    protected float currentHp;
    protected GameManager gameManager;
    protected UIManager uiManager;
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

        protected set
        {
            currentHp = Mathf.Clamp(value, 0, maxHp);
            OnHpChanged();
            Debug.Log($"{characterName} 남은 HP {currentHp}");

            //체력변경값
            //체력변경시 호출 ex.UI 등등
        }
    }

    protected virtual void Start()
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


        if (CurrentHp <= 0)
        {
            Die();
            SpawnDieEffect();
        }
            
        Debug.Log($"{characterName} 피격 {damage}");

    }

    protected virtual void OnHpChanged()
    {

    }


    public abstract void Die();

    protected void SpawnDieEffect()
    {
        if (dieEffect == null) return;
        PlayDieSound();
        GameObject fx = PoolManager.Instance.Get(dieEffect, transform.position, Quaternion.identity);
        PoolManager.Instance.Release(fx, dieEffectLifeTime);
    }

    private void PlayDieSound()
    {
        if (dieSfx == SfxType.None) return;                  // 설정 안 했으면 무시
        SoundManager.Instance.PlaySFX(dieSfx);
    }
}
