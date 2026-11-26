using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private Image hpBar;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private GameObject uiModifyMode;
    [SerializeField] private GameObject uiSelectedItemDescription;
    [SerializeField] private TMP_Text descriptionText;

    [SerializeField] private Inventory3DSlot[] inventorySlots;
    [SerializeField] private RectTransform[] inventoryAreas;

    public Inventory3DSlot[] InventorySlots => inventorySlots;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void UpdateHP(float current, float max)
    {
        hpText.text = $"{current}/{max}";
        if(hpBar != null)
        {
            hpBar.fillAmount = current / max;
        }
    }

    public void SetModifyActive(bool active)
    {
        uiModifyMode.SetActive(active);
    }

    public void SetItemDiscription(bool active, string name = null, string attackType = null, string damage = null)
    {
        uiSelectedItemDescription.SetActive(active);
        descriptionText.text = $"Name: {name}\nType: {attackType}\nDamage: {damage}";
    }

    public Inventory3DSlot GetInventorySlot(Vector2 mousePosition)
    {
        foreach (Inventory3DSlot slot in inventorySlots)
        {
            if (slot.Contains(mousePosition))
            {
                return slot;
            }
        }

        return null;
    }

    public bool IsPointerOverInventory(Vector2 mousePosition)
    {
        foreach (RectTransform inventoryArea in inventoryAreas)
        {
            Canvas canvas = inventoryArea.GetComponentInParent<Canvas>();

            Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

            if (RectTransformUtility.RectangleContainsScreenPoint(inventoryArea, mousePosition, uiCamera))
            {
                return true;
            }
        }

        return false;
    }
}
