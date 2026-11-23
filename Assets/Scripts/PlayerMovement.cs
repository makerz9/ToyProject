using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public static readonly int HashMove = Animator.StringToHash("Move");
    
    // private Animator playerAnimator;
    private CharacterPlayer characterPlayer;
    private PlayerInput playerInput;
    private Rigidbody playerRigidBody;
    
    private void Awake()
    {
        // playerAnimator = GetComponent<Animator>();
        characterPlayer = GetComponent<CharacterPlayer>();
        playerInput = GetComponent<PlayerInput>();
        playerRigidBody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        // playerAnimator.SetFloat(HashMove, playerInput.Move.magnitude);
    }
    
    private void FixedUpdate()
    {
        if(characterPlayer.GameManager.IsModifyMode)
        {
            return;
        }

        if(playerInput.Direction != Vector3.zero)
        {
            Vector3 targetDirection = playerInput.Direction;
            playerRigidBody.rotation = Quaternion.LookRotation(targetDirection);
        }
        
        Vector3 delta = playerInput.Move * characterPlayer.MoveSpeed * Time.deltaTime;
        playerRigidBody.MovePosition(playerRigidBody.position + delta);
    }
}
