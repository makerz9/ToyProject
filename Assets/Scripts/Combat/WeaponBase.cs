using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    [SerializeField] protected WeaponTableSO weaponTable;   // RangeGun에서 올라옴

    [SerializeField] protected int id;
    [SerializeField] protected string weaponName;
    [SerializeField] protected WeaponType weaponType;
    [SerializeField] protected float weaponDamage;
    [SerializeField] protected float weaponAttackInterval;
    [SerializeField] protected ParticleSystem settingParticle;

    public string WeaponName => weaponName;
    public WeaponType WeaponType => weaponType;
    public float WeaponDamage => weaponDamage;
    public float WeaponAttackInterval => weaponAttackInterval;

    protected bool isHolding;  // 지금 공격 버튼 누르는 중?


    protected GameManager gameManager;
    //public GameManager GameManager => gameManager;

    private float cooldown;
    [SerializeField] private SfxType setSfx = SfxType.None;


    void OnValidate() //Inspector에서 값을 바꿀 때마다 Unity가 에디터에서 자동으로 불러주는 함수
    {
        if (weaponTable == null || id == 0) return;   // 아직 준비 안 됐으면 패스
        LoadData();
    }

    private void LoadData()
    {
        WeaponData stat = weaponTable.Get(id);
        if (stat == null) return;                      // 못 찾으면 멈춤 (NullReference 방지)
        Init(stat);

    }


    protected virtual void Start()
    {
        LoadData();
        GameObject findGo = GameObject.FindGameObjectWithTag("GameController");
        gameManager = findGo.GetComponent<GameManager>();
    }



    protected virtual void Init(WeaponData stat)
    {
        id = stat.id;
        weaponName = stat.name;
        weaponType = stat.type;
        weaponDamage = stat.damage;
        weaponAttackInterval = stat.attackInterval;

    }



    protected virtual void Update()
    {
        cooldown -= Time.deltaTime;          // 입력 확인은 빼고 쿨타임만

    }

    public void TryFire()
    {
        //Debug.Log($"{weaponName} TryFire / 쿨타임 {cooldown}");
        if (cooldown > 0f) return;
        cooldown = weaponAttackInterval;
        Fire();
    }

    protected abstract void Fire();

    public void SetHolding(bool holding)
    {
        isHolding = holding;
    }


    public virtual void OnAttached()
    {
        SettingEffect();
        PlaySetSound();
    }
    public virtual void OnDetached()
    {
        SettingEffect();
        PlaySetSound();
    }

    protected void SettingEffect()
    {
        if (settingParticle != null)
        {
            // 이전 이펙트가 남아 있어도 처음부터 다시 터지게
            settingParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            settingParticle.Play();
        }
    }

    private void PlaySetSound()
    {
        if (setSfx == SfxType.None) return;                  // 설정 안 했으면 무시
        SoundManager.Instance.PlaySFX(setSfx);
    }
}
