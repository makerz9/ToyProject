using UnityEngine;
using UnityEngine.UI;

public class Inventory3DSlot : MonoBehaviour
{
    [SerializeField] private RawImage previewImage;
    [SerializeField] private Transform previewPoint;
    [SerializeField] private Camera previewCamera;
    [SerializeField] private RenderTexture renderTexture;
    [SerializeField] private LayerMask previewLayer;

    private RectTransform rectTransform;
    private Canvas canvas;

    private GameObject storedEquipment;
    private GameObject previewObject;

    public GameObject StoredEquipment => storedEquipment;

    public bool IsEmpty => storedEquipment == null;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        previewCamera.targetTexture = renderTexture;
        previewCamera.cullingMask = previewLayer;

        previewImage.texture = renderTexture;
        previewImage.enabled = false;
    }

    public bool Contains(Vector2 mousePosition)
    {
        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        return RectTransformUtility.RectangleContainsScreenPoint(
            rectTransform,
            mousePosition,
            uiCamera
        );
    }

    public bool Store(GameObject equipment)
    {
        if (!IsEmpty || equipment == null)
        {
            return false;
        }

        EquipmentPreviewInfo info =
            equipment.GetComponent<EquipmentPreviewInfo>();

        if (info == null || info.PreviewPrefab == null)
        {
            return false;
        }

        storedEquipment = equipment;

        
        previewObject = Instantiate(
            info.PreviewPrefab,
            previewPoint
        );

        previewObject.transform.localPosition = Vector3.zero;
        // previewObject.transform.localRotation = Quaternion.identity;

        SetPreviewLayer(previewObject.transform);

        previewImage.enabled = true;

        return true;
    }

    public GameObject Take()
    {
        GameObject equipment = storedEquipment;

        storedEquipment = null;

        if (previewObject != null)
        {
            Destroy(previewObject);
            previewObject = null;
        }

        previewImage.enabled = false;

        return equipment;
    }

    private void SetPreviewLayer(Transform target)
    {
        int layer = LayerMaskToLayer(previewLayer);

        target.gameObject.layer = layer;

        foreach (Transform child in target)
        {
            SetPreviewLayer(child);
        }
    }

    private int LayerMaskToLayer(LayerMask mask)
    {
        int value = mask.value;

        for (int i = 0; i < 32; i++)
        {
            if (value == (1 << i))
            {
                return i;
            }
        }

        Debug.LogError("Preview Layer는 하나만 선택해야 합니다.");
        return 0;
    }
}
