using UnityEngine;

[RequireComponent(typeof(Light))]
public class LightFlash : MonoBehaviour
{
    [SerializeField] private float duration = 0.25f;
    [SerializeField] private float startIntensity = 8f;
    [SerializeField] private bool flashOnEnable = true;   // 피격 이펙트용: 켜질 때 자동 번쩍

    private Light flashLight;
    private float timer;

    private void Awake()
    {
        flashLight = GetComponent<Light>();
        flashLight.enabled = false;                        // 처음엔 꺼 둠
    }

    private void OnEnable()
    {
        if (flashOnEnable) Flash();                        // 풀에서 꺼낼 때 (피격 이펙트)
    }

    // 밖에서 불러도 번쩍 (총구 이펙트)
    public void Flash()
    {
        timer = 0f;
        flashLight.intensity = startIntensity;
        flashLight.enabled = true;
    }

    private void Update()
    {
        if (!flashLight.enabled) return;

        timer += Time.deltaTime;
        float t = Mathf.Clamp01(timer / duration);
        float fade = (1f - t) * (1f - t);
        flashLight.intensity = startIntensity * fade;

        if (t >= 1f) flashLight.enabled = false;
    }
}