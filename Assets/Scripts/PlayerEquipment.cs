using UnityEngine;

public class PlayerEquipment : MonoBehaviour
{
    private enum EquipmentModifyState
    {
        None,
        Modify,
        Drag,
    }

    [SerializeField] private Camera mainCamera;
    [SerializeField] private GameObject[] equipmentPoints;
    [SerializeField] private GameObject[] equipmentPrefabs;
    [SerializeField] private GameObject[] equipments = new GameObject[4];
    public GameObject[] Equipments => equipments;
    private PlayerInput playerInput;
    private CharacterPlayer characterPlayer;
    private GameObject[] inventorySlots;
    private EquipmentModifyState state = EquipmentModifyState.None;

    private GameObject selectedObject;
    private GameObject currentEquipmentPoint;

    private Transform originalParent;
    private Vector3 originalLocalPosition;
    private Quaternion originalLocalRotation;
    private Vector3 originalLocalScale;
    private Vector3 dragOffset;
    private float dragHeight;
    private float inventoryHeight;
    private bool previousMouseLeft;

    private void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        characterPlayer = GetComponent<CharacterPlayer>();

        // 임시장착
        //transform.localScale = equipmentPrefabs[0].transform.localScale;
        equipments[0] = Instantiate(equipmentPrefabs[0], equipmentPoints[0].transform);
        //equipments[1] = Instantiate(equipmentPrefabs[1], equipmentPoints[1].transform);

        inventorySlots = UIManager.Instance.GetInventorySlots();
        inventoryHeight = inventorySlots[0].transform.position.y;
    }

    private void Update()
    {
        bool mouseDown = playerInput.MouseLeft && !previousMouseLeft;
        bool mouseUp = !playerInput.MouseLeft && previousMouseLeft;

        bool isModifyMode = characterPlayer.GameManager.IsModifyMode;

        switch (state)
        {
            case EquipmentModifyState.None:
                if (isModifyMode)
                {
                    state = EquipmentModifyState.Modify;
                    characterPlayer.transform.rotation = Quaternion.identity;
                }
                break;
            case EquipmentModifyState.Modify:
                if (!isModifyMode)
                {
                    state = EquipmentModifyState.None;
                }
                else if (mouseDown)
                {
                    SelectEquipment();
                }
                break;
            case EquipmentModifyState.Drag:
                if (!isModifyMode)
                {
                    RestoreEquipment();
                    state = EquipmentModifyState.None;
                }
                else if (mouseUp)
                {
                    DropEquipment();
                    state = EquipmentModifyState.Modify;
                }
                else if (playerInput.MouseLeft)
                {
                    DragEquipment();
                }
                break;
        }

        previousMouseLeft = playerInput.MouseLeft;
    }

    private void SelectEquipment()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit))
        {
            return;
        }

        if (!hit.collider.CompareTag("Equipment"))
        {
            return;
        }

        selectedObject = hit.collider.gameObject;

        originalParent = selectedObject.transform.parent;
        originalLocalPosition = selectedObject.transform.localPosition;
        originalLocalRotation = selectedObject.transform.localRotation;
        originalLocalScale = selectedObject.transform.localScale;

        dragHeight = selectedObject.transform.position.y;
        // dragHeight = transform.position.y;

        Plane plane = new Plane(Vector3.up, new Vector3(0f, dragHeight, 0f));

        if (plane.Raycast(ray, out float distance))
        {
            dragOffset = selectedObject.transform.position - ray.GetPoint(distance);
            // dragOffset = transform.position - ray.GetPoint(distance);
        }
        else
        {
            dragOffset = Vector3.zero;
        }

        selectedObject.transform.SetParent(null, true);

        currentEquipmentPoint = null;
        state = EquipmentModifyState.Drag;
    }

    private bool TryGetDragPosition(out Vector3 position)
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        Plane plane = new Plane(Vector3.up, new Vector3(0f, dragHeight, 0f));

        if (plane.Raycast(ray, out float distance))
        {
            position = ray.GetPoint(distance) + dragOffset;
            return true;
        }

        position = selectedObject.transform.position;
        return false;
    }

    private void DragEquipment()
    {
        if (!TryGetDragPosition(out Vector3 dragPosition))
        {
            return;
        }

        currentEquipmentPoint = FindEquipmentPoint(dragPosition);

        if (currentEquipmentPoint != null)
        {
            selectedObject.transform.SetPositionAndRotation(
                currentEquipmentPoint.transform.position,
                currentEquipmentPoint.transform.rotation
            );
        }
        else
        {
            selectedObject.transform.position = dragPosition;
        }
    }

    private GameObject FindEquipmentPoint(Vector3 dragPosition)
    {
        BoxCollider box = selectedObject.GetComponent<BoxCollider>();

        if (box == null)
        {
            return null;
        }

        Vector3 scale = selectedObject.transform.lossyScale;

        Vector3 center = dragPosition + selectedObject.transform.rotation * Vector3.Scale(box.center, scale);

        Vector3 halfExtents = Vector3.Scale(
            box.size * 0.5f,
            new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z))
        );

        Collider[] overlaps = Physics.OverlapBox(
            center,
            halfExtents,
            selectedObject.transform.rotation,
            ~0,
            QueryTriggerInteraction.Collide
        );

        GameObject nearestPoint = null;
        float nearestDistance = float.MaxValue;

        for (int i = 0; i < equipmentPoints.Length; i++)
        {
            if (equipments[i] != null &&
                equipments[i] != selectedObject)
            {
                continue;
            }

            BoxCollider pointCollider =
                equipmentPoints[i].GetComponent<BoxCollider>();

            if (pointCollider == null ||
                !pointCollider.enabled ||
                !pointCollider.gameObject.activeInHierarchy)
            {
                continue;
            }

            bool isOverlap = false;

            foreach (Collider overlap in overlaps)
            {
                if (overlap == pointCollider)
                {
                    isOverlap = true;
                    break;
                }
            }

            if (!isOverlap)
            {
                continue;
            }

            float distance = (equipmentPoints[i].transform.position - dragPosition).sqrMagnitude;

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestPoint = equipmentPoints[i];
            }
        }

        return nearestPoint;
    }

    private void DropEquipment()
    {
        GameObject targetPoint = null;

        if (TryGetDragPosition(out Vector3 dragPosition))
        {
            targetPoint = FindEquipmentPoint(dragPosition);
        }

        if (targetPoint == null)
        {
            // RestoreEquipment();
            selectedObject.transform.SetParent(null, false);

            selectedObject.transform.localPosition = dragPosition;
            characterPlayer.GameManager.AddMapItems(selectedObject);

            for (int i = 0; i < equipments.Length; i++)
            {
                if (equipments[i] == selectedObject)
                {
                    equipments[i] = null;
                }
            }

            ClearSelection();
            return;
        }

        int originalIndex = -1;
        int targetIndex = -1;

        for (int i = 0; i < equipments.Length; i++)
        {
            if (equipments[i] == selectedObject)
            {
                originalIndex = i;
            }

            if (equipmentPoints[i] == targetPoint)
            {
                targetIndex = i;
            }
        }

        if (targetIndex == -1)
        {
            RestoreEquipment();
            return;
        }

        if (originalIndex != -1)
        {
            equipments[originalIndex] = null;
        }

        selectedObject.transform.SetParent(targetPoint.transform, true);

        selectedObject.transform.localPosition = Vector3.zero;
        selectedObject.transform.localRotation = Quaternion.identity;

        equipments[targetIndex] = selectedObject;
        characterPlayer.GameManager.RemoveMapItems(selectedObject);

        ClearSelection();
    }

    private void RestoreEquipment()
    {
        if (selectedObject == null)
        {
            return;
        }

        selectedObject.transform.SetParent(originalParent, false);

        selectedObject.transform.localPosition = originalLocalPosition;
        selectedObject.transform.localRotation = originalLocalRotation;
        selectedObject.transform.localScale = originalLocalScale;

        ClearSelection();
    }

    private void ClearSelection()
    {
        selectedObject = null;
        currentEquipmentPoint = null;
        originalParent = null;
    }
}
