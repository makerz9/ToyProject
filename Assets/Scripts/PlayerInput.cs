using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    InputAction moveAction; //wasd
    InputAction buildModeAction; //tab
    InputAction attackAction; //mouse 0

    InputAction pointAction;      // 마우스 위치

    public static readonly string MoveAxisVertical = "Vertical";
    public static readonly string MoveAxisHorizontal = "Horizontal";
    public static readonly string LeftButton = "Fire1";

    [SerializeField] private Camera mainCamera;
    public Vector3 Move { get; private set; } 
    public Vector3 Direction { get; private set; }
    public bool MouseLeft  { get; private set; }
    private CharacterPlayer characterPlayer;
    private void Awake()
    {
        characterPlayer = GetComponent<CharacterPlayer>();
        moveAction = InputSystem.actions.FindAction("Move");
        buildModeAction = InputSystem.actions.FindAction("BuildMode");
        attackAction = InputSystem.actions.FindAction("Attack");
        pointAction = InputSystem.actions.FindAction("Point");
    }

    private void Update()
    {
        Vector2 mousePos = pointAction.ReadValue<Vector2>();          
        Ray cameraRay = mainCamera.ScreenPointToRay(mousePos);// Input.mousePosition 대신

        Plane groundPlane = new Plane(Vector3.up, transform.position);
        if (groundPlane.Raycast(cameraRay, out float distance))
        {
            Vector3 hitPosition = cameraRay.GetPoint(distance);
            Vector3 rotateDirection = hitPosition - transform.position;
            rotateDirection.y = 0f;
            if (rotateDirection.sqrMagnitude > 0.0001f)
            {
                Direction = rotateDirection.normalized;
            }
        }

        // 이동
        Vector2 input = moveAction.ReadValue<Vector2>();              // GetAxis 대신
        Vector3 moveDirection = new Vector3(input.x, 0f, input.y);
        //Vector3 moveDirection = Vector3.zero;
        //moveDirection.x = Input.GetAxis(MoveAxisHorizontal);
        //moveDirection.z = Input.GetAxis(MoveAxisVertical);
        if (moveDirection.magnitude > 1f)
        {
            moveDirection.Normalize();
        }
        Move = moveDirection;

        //MouseLeft = Input.GetButton(LeftButton);
        MouseLeft = attackAction.IsPressed();

        //if(Input.GetKeyDown(KeyCode.Tab))
        if (buildModeAction.WasPressedThisFrame())
        {
            characterPlayer.GameManager.SetModifyMode(!characterPlayer.GameManager.IsModifyMode);
        }
    }

    private void OnDisable()
    {
        Move = Vector3.zero;
        Direction = Vector3.zero;
        MouseLeft = false;
    }
}
