using UnityEngine;

public class PlayerEquipment : MonoBehaviour
{
    private enum EquipmentModifyState
    {
        None,
        Modify,
        Drag,
        Drop,
    }

    [SerializeField] private Camera mainCamera;
    [SerializeField] private GameObject[] equipmentPoints;
    [SerializeField] private GameObject[] equipmentPrefabs;
    [SerializeField] private GameObject[] equipments;
    private PlayerInput playerInput;
    private CharacterPlayer characterPlayer;
    private GameObject selectedObject;
    private bool isDrag = false;
    private EquipmentModifyState state = EquipmentModifyState.None;
    private Quaternion prevQuaternion;

    private void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        characterPlayer = GetComponent<CharacterPlayer>();

        equipments[0] = Instantiate(equipmentPrefabs[0], equipmentPoints[0].transform);
    }

    private void Update()
    {
        switch(state)
        {
            case EquipmentModifyState.None:
                if(characterPlayer.GameManager.IsModifyMode)
                {
                    state = EquipmentModifyState.Modify;
                    prevQuaternion = characterPlayer.transform.rotation;
                    characterPlayer.transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
                }
                break;
            case EquipmentModifyState.Modify:
                
                break;

            case EquipmentModifyState.Drag:
                break;

            case EquipmentModifyState.Drop:
                break;
        }

        if(!isDrag && playerInput.MouseLeft && characterPlayer.GameManager.IsModifyMode)
        {
            Ray cameraRay = mainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(cameraRay, out RaycastHit hit))
            {
                if(hit.collider.tag == "Equipment")
                {
                    selectedObject = hit.collider.gameObject;
                    isDrag = true;
                }
            }
        }

        if(isDrag)
        {
            Ray cameraRay = mainCamera.ScreenPointToRay(Input.mousePosition);
            Plane plane = new Plane(Vector3.up, new Vector3(0f, 1f, 0f));
            if (plane.Raycast(cameraRay, out float distance))
            {
                selectedObject.transform.position = cameraRay.GetPoint(distance);
            }
        }
    }
}
