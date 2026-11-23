using UnityEngine;

public abstract class CharacterBase : MonoBehaviour
{
    protected int id;
    protected string name;
    protected float maxHp;
    protected float moveSpeed;

    protected virtual void OnEnable()
    {
        
    }
    
    protected virtual void OnDisable()
    {
        
    }
}
