using System;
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
    [SerializeField] private Transform equipmentStorage;

    [SerializeField] private float inventoryDragHeight = 1f;
    [SerializeField] private float snapPadding = 0.1f;
    [SerializeField] private float snapReleasePadding = 0.2f;
    [SerializeField] private bool allowMapDrop = true;

    public GameObject[] Equipments => equipments;
    private PlayerInput playerInput;
    private CharacterPlayer characterPlayer;
    private EquipmentModifyState state = EquipmentModifyState.None;

    private GameObject selectedObject;
    public GameObject SelectedObject
    {
        get => selectedObject;
        set
        {
            selectedObject = value;

            if (value == null)
            {
                UIManager.Instance.SetItemDiscription(false);
            }
            else
            {
                selectedObject = value;
                
                WeaponBase weapon = selectedObject.GetComponent<WeaponBase>();
                if(weapon == null)
                {
                    Debug.Log("noWeaponBase");
                    return;
                }

                UIManager.Instance.SetItemDiscription(
                true,
                weapon.WeaponName,
                Convert.ToString(weapon.WeaponType),
                Convert.ToString(weapon.WeaponDamage));
            }
        }
    }
    private GameObject currentEquipmentPoint;
    private Inventory3DSlot sourceInventorySlot;

    private Transform originalParent;
    private Vector3 originalLocalPosition;
    private Quaternion originalLocalRotation;
    private Vector3 originalLocalScale;

    private Quaternion dragRotation;
    private Vector3 dragScale;
    private Vector3 dragOffset;
    private float dragHeight;

    private bool previousMouseLeft;

    private void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        characterPlayer = GetComponent<CharacterPlayer>();

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        // 임시장착
        //transform.localScale = equipmentPrefabs[0].transform.localScale;
        equipments[0] = Instantiate(equipmentPrefabs[0], equipmentPoints[0].transform);
        //equipments[1] = Instantiate(equipmentPrefabs[1], equipmentPoints[1].transform);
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
                    characterPlayer.transform.rotation = Quaternion.identity;

                    Physics.SyncTransforms();

                    state = EquipmentModifyState.Modify;
                }
                break;
            case EquipmentModifyState.Modify:
                if (!isModifyMode)
                {
                    state = EquipmentModifyState.None;
                    // UIManager.Instance.SetMouseOverDiscription(false);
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
        Vector2 mousePosition = Input.mousePosition;

        Inventory3DSlot slot = UIManager.Instance.GetInventorySlot(mousePosition);

        if (slot != null)
        {
            if (!slot.IsEmpty)
            {
                SelectInventoryEquipment(slot);
            }

            return;
        }

        if (UIManager.Instance.IsPointerOverInventory(mousePosition))
        {
            return;
        }
        
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        Physics.SyncTransforms();
        
        RaycastHit[] hits = Physics.RaycastAll(
            ray,
            Mathf.Infinity,
            ~0,
            QueryTriggerInteraction.Collide
        );

        GameObject equipment = null;
        float nearestDistance = float.MaxValue;

        foreach (RaycastHit hit in hits)
        {
            if (!hit.collider.CompareTag("Equipment"))
            {
                continue;
            }

            if (hit.distance < nearestDistance)
            {
                nearestDistance = hit.distance;
                equipment = hit.collider.gameObject;
            }
        }

        if (equipment == null)
        {
            return;
        }

        SelectedObject = equipment;


        SaveOriginalTransform();

        sourceInventorySlot = null;

        dragHeight = SelectedObject.transform.position.y;
        dragRotation = SelectedObject.transform.rotation;

        Plane plane = new Plane(Vector3.up, new Vector3(0f, dragHeight, 0f));

        if (plane.Raycast(ray, out float distance))
        {
            dragOffset = SelectedObject.transform.position - ray.GetPoint(distance);
        }
        else
        {
            dragOffset = Vector3.zero;
        }

        SelectedObject.transform.SetParent(null, true);

        dragRotation = SelectedObject.transform.rotation;
        dragScale = SelectedObject.transform.lossyScale;

        bool fromPoint = originalParent != null &&
                 System.Array.IndexOf(equipmentPoints, originalParent.gameObject) >= 0;
        currentEquipmentPoint = fromPoint ? originalParent.gameObject : null;

        state = EquipmentModifyState.Drag;
    }

    private void SelectInventoryEquipment(Inventory3DSlot slot)
    {
        SelectedObject = slot.StoredEquipment;

        if (SelectedObject == null)
        {
            return;
        }

        SaveOriginalTransform();

        sourceInventorySlot = slot;

        slot.Take();

        SelectedObject.transform.SetParent(null, true);
        SelectedObject.SetActive(true);

        dragHeight = inventoryDragHeight;
        dragOffset = Vector3.zero;

        dragRotation = SelectedObject.transform.rotation;
        dragScale = SelectedObject.transform.lossyScale;

        if (TryGetDragPosition(out Vector3 position))
        {
            SelectedObject.transform.position = position;
        }

        currentEquipmentPoint = null;
        state = EquipmentModifyState.Drag;
    }

    private void SaveOriginalTransform()
    {
        originalParent = SelectedObject.transform.parent;
        originalLocalPosition = SelectedObject.transform.localPosition;
        originalLocalRotation = SelectedObject.transform.localRotation;
        originalLocalScale = SelectedObject.transform.localScale;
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

        position = SelectedObject.transform.position;
        return false;
    }

    private void DragEquipment()
    {
        if (!TryGetDragPosition(out Vector3 dragPosition))
        {
            return;
        }

        GameObject previousPoint = currentEquipmentPoint;

        dragPosition.y = 0.5f;

        if (UIManager.Instance.IsPointerOverInventory(Input.mousePosition))
        {
            currentEquipmentPoint = null;

            SelectedObject.transform.SetPositionAndRotation(dragPosition, dragRotation);

            return;
        }

        currentEquipmentPoint = FindEquipmentPoint(dragPosition);

        if (currentEquipmentPoint != null)
        {
            SelectedObject.transform.SetPositionAndRotation(
                currentEquipmentPoint.transform.position,
                currentEquipmentPoint.transform.rotation
            );
        }
        else
        {
            SelectedObject.transform.SetPositionAndRotation(dragPosition, dragRotation);
        }

        if (previousPoint != currentEquipmentPoint)                     // 값이 바뀐 순간만
            OnSnapChanged(currentEquipmentPoint);
    }

    private void OnSnapChanged(GameObject newPoint)
    {
        if (!selectedObject.TryGetComponent(out WeaponBase weapon)) return;

        if (newPoint != null) weapon.OnAttached();           // 붙음
        else weapon.OnDetached();           // 떨어짐
    }

    private GameObject FindEquipmentPoint(Vector3 dragPosition)
    {
        BoxCollider box = SelectedObject.GetComponent<BoxCollider>();

        if (box == null)
        {
            return null;
        }

        Vector3 center = dragPosition + dragRotation * Vector3.Scale(box.center, dragScale);
        
        Vector3 halfExtents = Vector3.Scale(
            box.size * 0.5f,
            new Vector3(Mathf.Abs(dragScale.x), Mathf.Abs(dragScale.y), Mathf.Abs(dragScale.z))
        );

        if (currentEquipmentPoint != null)
        {
            int currentIndex = System.Array.IndexOf(
                equipmentPoints,
                currentEquipmentPoint
            );

            if (IsPointAvailable(currentIndex) &&
                IsOverlappingPoint(
                    center,
                    halfExtents,
                    currentEquipmentPoint,
                    snapPadding + snapReleasePadding
                ))
            {
                return currentEquipmentPoint;
            }
        }

        GameObject nearestPoint = null;
        float nearestDistance = float.MaxValue;

        for (int i = 0; i < equipmentPoints.Length; i++)
        {
            if (!IsPointAvailable(i))
            {
                continue;
            }

            GameObject point = equipmentPoints[i];

            if (!IsOverlappingPoint(center, halfExtents, point, snapPadding))
            {
                continue;
            }

            float distance = (
                point.transform.position - dragPosition
            ).sqrMagnitude;

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestPoint = point;
            }
        }

        return nearestPoint;
    }

    private bool IsPointAvailable(int index)
    {
        if (index < 0 ||
            index >= equipmentPoints.Length ||
            index >= equipments.Length)
        {
            return false;
        }

        if (equipmentPoints[index] == null)
        {
            return false;
        }

        // 이미 다른 장비가 장착된 지점은 제외
        if (equipments[index] != null &&
            equipments[index] != SelectedObject)
        {
            return false;
        }

        BoxCollider box =
            equipmentPoints[index].GetComponent<BoxCollider>();

        return box != null &&
               box.enabled &&
               box.gameObject.activeInHierarchy;
    }

    private bool IsOverlappingPoint(Vector3 center, Vector3 halfExtents, GameObject point, float padding)
    {
        BoxCollider pointCollider = point.GetComponent<BoxCollider>();

        if (pointCollider == null)
        {
            return false;
        }

        Vector3 checkExtents = halfExtents + Vector3.one * Mathf.Max(0f, padding);

        Collider[] overlaps = Physics.OverlapBox(
            center,
            checkExtents,
            dragRotation,
            ~0,
            QueryTriggerInteraction.Collide
        );

        foreach (Collider overlap in overlaps)
        {
            if (overlap == pointCollider)
            {
                return true;
            }
        }

        return false;
    }

    private void DropEquipment()
    {
        // 함수들이 selectedObject를 비우기 전에, 무기를 먼저 꺼내 두기
        selectedObject.TryGetComponent(out WeaponBase weapon);

        Vector2 mousePosition = Input.mousePosition;
        Inventory3DSlot slot = UIManager.Instance.GetInventorySlot(mousePosition);

        if (slot != null)
        {
            if (slot.IsEmpty)
            {
                StoreEquipment(slot);
            }
            else
            {
                RestoreEquipment();
            }

            return;
        }

        if (UIManager.Instance.IsPointerOverInventory(mousePosition))
        {
            RestoreEquipment();
            return;
        }

        if (TryGetDragPosition(out Vector3 dragPosition))
        {
            dragPosition.y = 0.5f;
            GameObject targetPoint = FindEquipmentPoint(dragPosition);

            

            if (targetPoint != null)
            {
                EquipObject(targetPoint);
                return;
            }

            if (allowMapDrop)
            {
                PlaceOnMap(dragPosition);
                return;
            }

            RestoreEquipment();
        }
    }

    private void StoreEquipment(Inventory3DSlot slot)
    {
        if (!slot.Store(SelectedObject))
        {
            RestoreEquipment();
            return;
        }

        RemoveEquippedReference();

        characterPlayer.GameManager.RemoveMapItems(SelectedObject);

        SelectedObject.transform.SetParent(equipmentStorage, true);
        SelectedObject.SetActive(false);

        ClearSelection();
    }

    private void EquipObject(GameObject targetPoint)
    {
        int targetIndex = System.Array.IndexOf(equipmentPoints, targetPoint);

        if (!IsPointAvailable(targetIndex))
        {
            RestoreEquipment();
            return;
        }

        RemoveEquippedReference();

        SelectedObject.transform.SetParent(targetPoint.transform, true);

        SelectedObject.transform.localPosition = Vector3.zero;
        SelectedObject.transform.localRotation = Quaternion.identity;

        equipments[targetIndex] = SelectedObject;

        characterPlayer.GameManager.RemoveMapItems(SelectedObject);

        ClearSelection();
    }

    private void PlaceOnMap(Vector3 position)
    {
        RemoveEquippedReference();

        SelectedObject.transform.SetParent(null, true);

        SelectedObject.transform.SetPositionAndRotation(position, dragRotation);

        characterPlayer.GameManager.AddMapItems(SelectedObject);

        ClearSelection();
    }

    private void RemoveEquippedReference()
    {
        for (int i = 0; i < equipments.Length; i++)
        {
            if (equipments[i] == SelectedObject)
            {
                equipments[i] = null;
                break;
            }
        }
    }

    private void RestoreEquipment()
    {
        if (SelectedObject == null)
        {
            return;
        }

        SelectedObject.transform.SetParent(originalParent, false);

        SelectedObject.transform.localPosition = originalLocalPosition;
        SelectedObject.transform.localRotation = originalLocalRotation;
        SelectedObject.transform.localScale = originalLocalScale;

        if (sourceInventorySlot != null)
        {
            if (sourceInventorySlot.Store(SelectedObject))
            {
                SelectedObject.SetActive(false);
            }
            else
            {
                Debug.LogError("Inventory 장비 복원에 실패했습니다.");
            }
        }

        ClearSelection();
    }

    private void ClearSelection()
    {
        SelectedObject = null;
        currentEquipmentPoint = null;
        sourceInventorySlot = null;
        originalParent = null;
    }
}
