using System.Collections.Generic;
using UnityEngine;

public abstract class DataTableSO<T> : ScriptableObject where T : ICsvData, new()
{
    [SerializeField] private TextAsset csv;
    public List<T> rows = new List<T>();

    [System.NonSerialized] //저장안함
    Dictionary<int, T> dict;

    private void OnEnable() => dict = null;

    public T Get(int id)
    {
        if(dict == null)
        {
            dict = new Dictionary<int, T>();
            foreach (var row in rows)
                dict[row.Id] = row; //!@#
        }

        if(dict.TryGetValue(id, out T value))
            return value;

        Debug.LogError($"[{name}] id {id} 없음");
        return default;

    }

#if UNITY_EDITOR
    //[ContextMenu("CSV 불러오기")]
    public void ImportCsv()
    {
        if(csv == null)
        {
            Debug.LogError($"[{name}] CSV 파일이 연결되지 않음");
            return;
        }

        rows = CsvReader.Read<T>(csv);
        dict = null; //!@#

        UnityEditor.EditorUtility.SetDirty(this);   // "바뀌었다"고 표시
        UnityEditor.AssetDatabase.SaveAssets();     // 파일에 저장

        Debug.Log($"[{name}] {rows.Count}개 불러옴");
    }

#endif



}

