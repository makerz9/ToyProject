using UnityEngine;
using System.Collections.Generic;

public static class CsvReader
{
    // T: ICsvData를 지키고, new T()로 만들 수 있는 타입
    public static List<T> Read<T>(TextAsset csv) where T : ICsvData, new()
    {
        List<T> list = new List<T>(); //string, int, float등등 다 올수있어서 T
        string[] lines = csv.text.Split('\n'); //줄바꿈마다 남기기

        for (int i = 1; i < lines.Length; i++) //0 아닌이유: 0이면 헤더도 잡힌다
        {
            string line = lines[i].Trim(); // 줄 끝 \r, 공백 제거
            if(string.IsNullOrEmpty(line)) continue; //빈줄 건뛰

            string[] v = line.Split(','); //콤마마다 나누기
            for (int j = 0; j < v.Length; j++)
                v[j] = v[j].Trim(); //칸마다 앞뒤공백제거

            T row = new T(); //!@#
            try
            {
                row.Parse(v); //!@#!@#
                list.Add(row); //!@#!@#
            }
            catch (System.Exception ex)
            {
                //틀린줄
                Debug.LogError($"[{csv.name}] {i + 1}번째 줄 오류: {line}\n{ex.Message}");
            }
        }
        return list;
    }

}
