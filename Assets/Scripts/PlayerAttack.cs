using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private PlayerEquipment equipment;
    private PlayerInput playerInput;
    private CharacterPlayer characterPlayer;

    private void Awake()
    {
        equipment = GetComponent<PlayerEquipment>();
        playerInput = GetComponent<PlayerInput>();
        characterPlayer = GetComponent<CharacterPlayer>();
    }


    private void Update()
    {
        if (characterPlayer.GameManager.IsModifyMode) return;
        if (!playerInput.MouseLeft) return;

        foreach (GameObject eq in equipment.Equipments)
        {
            if(eq == null)continue;

            if (eq.TryGetComponent(out WeaponBase weapon))
                weapon.TryFire();
        }
            
    }
}