using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    public static HitStop Instance { get; private set; }

    [SerializeField] private float stopScale = 0.05f;   // 거의 멈춤 (0이면 게임 오버와 구분이 안 돼서 0.05)

    private float endTime;          // 히트스탑이 끝나는 실제 시각
    private bool isStopping;
    private float originalScale = 1f;

    private void Awake() => Instance = this;

    public void Stop(float duration)
    {
        endTime = Mathf.Max(endTime, Time.unscaledTime + duration);   // 연속 처치 → 끝나는 시간 연장
        if (isStopping) return;                                       // 이미 멈춘 중이면 연장만
        if (Time.timeScale == 0f) return;                             // 게임 오버나 일시정지 중이면 무시
        StartCoroutine(StopRoutine());
    }

    private IEnumerator StopRoutine()
    {
        isStopping = true;
        originalScale = Time.timeScale;
        Time.timeScale = stopScale;                                   // 시간 거의 멈춤

        while (Time.unscaledTime < endTime)                           // 실제 시간으로 기다림
            yield return null;

        if (Mathf.Approximately(Time.timeScale, stopScale))           // 다른 곳에서 안 바꿨을 때만
            Time.timeScale = originalScale;                           // 원래 속도로

        isStopping = false;
    }
}