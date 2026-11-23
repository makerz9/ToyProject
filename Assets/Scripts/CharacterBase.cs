using UnityEngine;

public abstract class CharacterBase : MonoBehaviour
{
    protected int id;
    protected string characterName;
    protected float maxHp;
    protected float moveSpeed = 15f;

    protected virtual void OnEnable()
    {
        
    }
    
    protected virtual void OnDisable()
    {
        
    }

    public virtual void OnDamaged()
    {
        
    }
}
