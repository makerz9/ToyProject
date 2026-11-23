using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public static readonly string MoveAxisVertical = "Vertical";
    public static readonly string MoveAxisHorizontal = "Horizontal";
    public static readonly string FireButton = "Fire1";

    [SerializeField] private Camera mainCamera;
    public Vector3 Move { get; private set; } 
    public Vector3 Direction { get; private set; }
    public bool Fire  { get; private set; }

    private void Update()
    {
        Ray cameraRay = mainCamera.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, transform.position);
        if (groundPlane.Raycast(cameraRay, out float distance))
        {
            Vector3 hitPosition = cameraRay.GetPoint(distance);
            Vector3 rotateDirection = hitPosition - transform.position;
            rotateDirection.y = 0f;
            if (rotateDirection.sqrMagnitude > 0.0001f)
            {
                rotateDirection.Normalize();
                Direction = rotateDirection;
            }
        }

        Vector3 moveDirection = Vector3.zero;
        moveDirection.x = Input.GetAxis(MoveAxisHorizontal);
        moveDirection.z = Input.GetAxis(MoveAxisVertical);
        if(moveDirection.magnitude > 1f)
        {
            moveDirection.Normalize();
        }
        Move = moveDirection;

        Fire = Input.GetButton(FireButton);
    }

    private void OnDisable()
    {
        Move = Vector3.zero;
        Direction = Vector3.zero;
        Fire = false;
    }
}
