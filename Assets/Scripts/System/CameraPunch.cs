using System.Collections;
using UnityEngine;
using Cinemachine;

public class CameraPunch : MonoBehaviour
{
    public static CameraPunch Instance { get; private set; }

    [SerializeField] private CinemachineVirtualCamera vcam;
    [SerializeField] private float punchAmount = 2.5f;   // 얼마나 당길지 (FOV 감소량)
    [SerializeField] private float returnTime = 0.5f;   // 돌아오는 시간

    private float baseFov;
    private Coroutine routine;

    private void Awake()
    {
        Instance = this;
        if (vcam == null) vcam = GetComponent<CinemachineVirtualCamera>();
        baseFov = vcam.m_Lens.FieldOfView;              // 원래 FOV 기억
    }

    public void Punch()
    {
        if (routine != null) StopCoroutine(routine);    // 연속 처치 → 처음부터
        routine = StartCoroutine(PunchRoutine());
    }

    private IEnumerator PunchRoutine()
    {
        float timer = 0f;
        while (timer < returnTime)
        {
            timer += Time.unscaledDeltaTime;            // 히트스탑 중에도 진행
            float t = Mathf.Clamp01(timer / returnTime);
            float zoom = (1f - t) * (1f - t);           // 1 → 0
            vcam.m_Lens.FieldOfView = baseFov - punchAmount * zoom;
            yield return null;
        }
        vcam.m_Lens.FieldOfView = baseFov;
        routine = null;
    }

    private void OnDisable()
    {
        if (vcam != null) vcam.m_Lens.FieldOfView = baseFov;   // 꺼질 때 원래대로
    }
}