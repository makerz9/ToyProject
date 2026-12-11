using UnityEngine;

public class ScalePulse : MonoBehaviour
{
    [SerializeField] private float duration = 1f;        // 커졌다 작아지는 한 번에 걸리는 시간
    [SerializeField] private float maxScale = 1.2f;      // 원래 크기의 몇 배까지 커질지
    [SerializeField] private bool loop = true;           // 계속 반복할지
    [SerializeField] private bool playOnEnable = true;   // 켜질 때 자동 시작
    [SerializeField] private bool useUnscaledTime;       // 히트스탑이나 일시정지 중에도 움직일지

    private Vector3 baseScale;
    private float timer;
    private bool isPlaying;

    private void Awake() => baseScale = transform.localScale;   // 원래 크기 기억

    private void OnEnable()                                     // 풀에서 재사용 대응
    {
        transform.localScale = baseScale;
        if (playOnEnable) Play();
    }

    // 밖에서 불러서 한 번 펄스
    public void Play()
    {
        timer = 0f;
        isPlaying = true;
    }

    private void Update()
    {
        if (!isPlaying) return;

        timer += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

        // 한 번만 재생이면 끝났을 때 원래 크기로 멈춤
        if (!loop && timer >= duration)
        {
            transform.localScale = baseScale;
            isPlaying = false;
            return;
        }

        float t = (timer % duration) / duration;          // ① 0 → 1 (1초마다 반복)
        float upDown = 1f - Mathf.Abs(t * 2f - 1f);       // ② 0 → 1 → 0 (커졌다 작아짐)
        float eased = Mathf.SmoothStep(0f, 1f, upDown);   // ③ 시작과 끝을 부드럽게
        transform.localScale = baseScale * Mathf.Lerp(1f, maxScale, eased);   // ④ 실제 크기
    }
}