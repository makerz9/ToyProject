using UnityEngine;

public class BeamShrink : MonoBehaviour
{
    [SerializeField] private float duration = 0.3f;   // 가늘어지는 시간

    private Vector3 startScale;
    private float timer;

    private void Start()
    {
        startScale = transform.localScale;               // 처음 크기 기억
    }

    private void Update()
    {
        timer += Time.deltaTime;
        float t = timer / duration;                   // 0 → 1

        float thickness = Mathf.Lerp(1f, 0f, t);      // 굵기 비율 1 → 0

        transform.localScale = new Vector3(
            startScale.x * thickness,                    // 좌우 줄이기
            startScale.y,                 // 상하 줄이기
            startScale.z * thickness);                       // 길이는 그대로

        if (t >= 1f)
            Destroy(gameObject);///$%^
    }
}