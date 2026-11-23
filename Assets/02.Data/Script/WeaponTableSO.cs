// WeaponTableSO.cs
using UnityEngine;

[CreateAssetMenu(menuName = "Data/WeaponTable")]
public class WeaponTableSO : DataTableSO<WeaponData>
{
#if UNITY_EDITOR
    [ContextMenu("CSV 불러오기")]
    void Import() => ImportCsv();      // 부모의 불러오기 함수 실행
#endif
}