using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private Image hpBar;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private GameObject uiModifyMode;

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
        hpBar.fillAmount = current / max;
    }

    public void SetModifyActive(bool active)
    {
        uiModifyMode.SetActive(active);
    }

    public GameObject[] GetInventorySlots()
    {
        if(uiModifyMode == null)
        {
            Debug.LogError("uiModifyMode is Null");
            return null;
        }

        GameObject[] inventorySlots = GameObject.FindGameObjectsWithTag("Inventory");
        return inventorySlots;
    }
}
