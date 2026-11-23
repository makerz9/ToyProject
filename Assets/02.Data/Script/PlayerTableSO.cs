using UnityEngine;

[CreateAssetMenu(menuName = "Data/PlayerTable")]
public class PlayerTableSO : DataTableSO<PlayerStat>
{
#if UNITY_EDITOR
    [ContextMenu("CSV 불러오기")]
    void Import() => ImportCsv();      // 부모의 불러오기 함수 실행
#endif
}