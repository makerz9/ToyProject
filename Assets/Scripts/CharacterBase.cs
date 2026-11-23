using UnityEngine;
using System.Collections.Generic;

public abstract class CharacterBase : MonoBehaviour
{
    [SerializeField] protected int id;
    [SerializeField] protected string characterName;
    [SerializeField] protected float maxHp;
    [SerializeField] protected float moveSpeed = 5f;

    public float MoveSpeed => moveSpeed;  

    protected virtual void OnEnable()
    {
        
    }
    
    protected virtual void OnDisable()
    {
        
    }

    protected virtual void Init(UnitStat stat)
    {
        characterName = stat.name;
        maxHp = stat.maxHp;
        moveSpeed = stat.moveSpeed;
    }

    public virtual void OnDamaged()
    {
        
    }
}
