using System.Collections.Generic;
using UnityEngine;


//화면 밖 적 위치를 표시해주는 스크립트
//1.적 한 마리씩 돌면서
//2. 화면 밖인지 확인하고
//3. 밖이면 → 화면 가장자리에 화살표 놓기

//적의 월드 좌표를 스크린 좌표로 바꿔서 화면 밖인지 확인
//밖이면 화면 중심에서 적 방향을 구함 (normalized)
//그 방향으로 벽에 닿는 위치를 계산해서 화살표를 놓음
//Atan2로 각도를 구해서 적 쪽으로 회전
public class OffscreenIndicator : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private RectTransform indicatorPrefab;   // ↑ 방향 화살표 UI
    [SerializeField] private float margin = 40f;              // 화면 끝에서 안쪽으로 띄울 거리

    private readonly List<RectTransform> indicators = new();

    

    private void LateUpdate()
    {
        Vector2 center = new Vector2(Screen.width, Screen.height) * 0.5f;
        int used = 0;

        foreach (CharacterEnemy enemy in enemySpawner.Enemies)
        {
            if (enemy == null) continue;

            Vector3 sp = cam.WorldToScreenPoint(enemy.transform.position);

            //카메라 뒤에있으면 뒤집혀서 반대로 바꿔주기
            if (sp.z < 0)
            {
                sp.x = Screen.width - sp.x;
                sp.y = Screen.height - sp.y;
            }

            //화면 안이면 건너뜀
            bool onScreen = sp.z > 0 &&
                            sp.x >= 0 && sp.x <= Screen.width &&
                            sp.y >= 0 && sp.y <= Screen.height;
            if (onScreen) continue;

            Vector2 dir = ((Vector2)sp - center).normalized; //!@#

            //
            Vector2 half = center - Vector2.one * margin;
            float scale = Mathf.Min(half.x / Mathf.Abs(dir.x), half.y / Mathf.Abs(dir.y));
            Vector2 edgePos = center + dir * scale;

            //
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            RectTransform ind = GetIndicator(used++);
            ind.position = edgePos;
            ind.rotation = Quaternion.Euler(0f, 0f, angle - 90f);   // 화살표 그림이 ↑라서 -90
        }

        // 이번 프레임에 안 쓴 화살표는 숨김
        for (int i = used; i < indicators.Count; i++)
            indicators[i].gameObject.SetActive(false);


    }

    // 화살표가 모자라면 하나 더 만들고, 있으면 꺼내서 켬
    private RectTransform GetIndicator(int index)
    {
        if (index >= indicators.Count)
            indicators.Add(Instantiate(indicatorPrefab, transform));

        RectTransform ind = indicators[index];
        ind.gameObject.SetActive(true);
        return ind;
    }
}
