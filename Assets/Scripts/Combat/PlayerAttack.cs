using UnityEngine;
using static Cinemachine.CinemachineOrbitalTransposer;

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
        bool holding = !characterPlayer.GameManager.IsModifyMode && playerInput.MouseLeft;

        foreach (GameObject eq in equipment.Equipments)
        {
            if (eq == null) continue;
            if (!eq.TryGetComponent(out WeaponBase weapon)) continue;

                weapon.SetHolding(holding);              // 누르는 중인지 항상 알려주기
            if (holding)
                weapon.TryFire();
            
        }



    }
}