using UnityEngine;

public class EquipmentSpawner : MonoBehaviour
{
    public GameObject[] equipments;

    public GameObject CreateEquipment(Vector3 position)
    {//&*(
        return Instantiate(equipments[Random.Range(0, equipments.Length)], position, Quaternion.identity);
    }
}
