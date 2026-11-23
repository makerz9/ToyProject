// EnemyTableSO.cs
using UnityEngine;

[CreateAssetMenu(menuName = "Data/EnemyTable")]
public class EnemyTableSO : DataTableSO<EnemyStat>
{
#if UNITY_EDITOR
    [ContextMenu ("CSV 불러오기")]
    void Import() => ImportCsv();      // 부모의 불러오기 함수 실행
#endif
}