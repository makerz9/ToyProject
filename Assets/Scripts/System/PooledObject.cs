using System.Collections;
using UnityEngine;
using UnityEngine.Pool;


//===================
//"반납 담당" 스크립트

public class PooledObject : MonoBehaviour
{

    //내가 돌아갈 풀". PoolManager가 총알을 만들 때 여기에 풀을 넣어 줘요.
    public ObjectPool<GameObject> Pool { get; set; }

    //나 지금 반납된 상태?
    bool released; //!@#


    //풀에서 꺼낼 때 "이제 사용 중"으로 표시
    //PoolManager의 actionOnGet이 꺼낼 때마다 불러
    public void OnGet() => released = false; //!@#


    // ==지금 반납하기: Release()==
    public void Release() 
    {
        if (released) return; //released true면 중지
        released = true; //반납됨 체크
        Pool.Release(gameObject);//내 풀에 나를 넣음
    }

    /// == 몇 초 뒤에 반납하기 ==
    public void ReleaseAfter(float delay) => StartCoroutine(ReleaseRoutine(delay));


    IEnumerator ReleaseRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        Release();
    }
}
