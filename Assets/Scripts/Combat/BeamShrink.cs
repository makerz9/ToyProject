using UnityEngine;

public class BeamShrink : MonoBehaviour
{
    [SerializeField] private float duration = 0.5f;   // 가늘어지는 시간

    private Vector3 originalScale;   // 프리팹 원래 크기 (한 번만 기억)
    private Vector3 startScale;      // 이번 발사 때 시작 크기
    private float timer;
    private bool started;


    private void Awake()
    {
        originalScale = transform.localScale;          // 처음 만들어질 때 딱 한 번
    }

    private void OnEnable()
    {
        transform.localScale = originalScale;          // 0으로 줄어든 크기 복구
        timer = 0f;                                    // 타이머 처음부터
        started = false;
    }

    private void Update()
    {
        if (!started)                                  // 원래 Start가 하던 일
        {
            startScale = transform.localScale;         // 총구에 붙은 뒤의 크기 기억
            started = true;
        }


        timer += Time.deltaTime;
        float t = timer / duration;                   // 0 → 1
        float thickness = Mathf.Lerp(1f, 0f, t);      // 굵기 비율 1 → 0

        transform.localScale = new Vector3(
            startScale.x * thickness,                    // 좌우 줄이기
            startScale.y,                 // 상하 줄이기
            startScale.z * thickness);                       // 길이는 그대로

        if (t >= 1f)
        {
            PooledObject po = GetComponentInParent<PooledObject>();
            if (po != null) po.Release();
        }
    }
}