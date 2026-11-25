using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool IsModifyMode { get; private set; }
    [SerializeField] private UIManager uiManager;
    private EquipmentSpawner equipmentSpawner;
    private Transform playerTransform;  // 플레이어 주면 아이템 생성을 위한 임시변수.

    private List<GameObject> itemList;

    private void Start()
    {
        equipmentSpawner = GetComponent<EquipmentSpawner>();

        GameObject findGo = GameObject.FindGameObjectWithTag("Player");
        playerTransform = findGo.transform;

        itemList = new List<GameObject>();
    }

    private void Update() // 아이템 생성 테스트용
    {
        if(Input.GetKeyDown(KeyCode.C))
        {
            StageClear();
        }
    }

    public void SetModifyMode(bool modifyMode)
    {
        IsModifyMode = modifyMode;
        if(uiManager != null)
        {
            uiManager.SetModifyActive(IsModifyMode);
        }
    }

    public void StageClear()
    {
        Vector3 playerPosition = playerTransform.position;
        playerPosition.x += Random.Range(-2, 2);
        playerPosition.z += Random.Range(-2, 2);
        itemList.Add(equipmentSpawner.CreateEquipment(playerPosition));
    }

    public void StageChange()
    {
        MapItemsClear();
    }

    public void AddMapItems(GameObject gameObject)
    {
        itemList.Add(gameObject);
    }

    public void RemoveMapItems(GameObject gameObject)
    {
        itemList.Remove(gameObject);
    }

    public void MapItemsClear()
    {
        foreach(var item in itemList)
        {
            Destroy(item.gameObject);
        }

        itemList.Clear();
    }

    // public GameObject[] GetUIInventorySlots()
    // {
    //     if()
    // }
}
