using UnityEngine;

public class PlayerThrusterFX : MonoBehaviour
{
    [SerializeField] private ParticleSystem up;
    [SerializeField] private ParticleSystem down;
    [SerializeField] private ParticleSystem left;
    [SerializeField] private ParticleSystem right;
    [SerializeField] private float deadZone = 0.1f;   // 아주 작은 값은 무시

    private PlayerInput playerInput;
    private CharacterPlayer characterPlayer;

    private ParticleSystem[] systems;    // 분사구 4개 묶음
    private float[] maxRates;            // 원래 최대 Rate
    private float[] currentRates;        // 지금 Rate

    [SerializeField] private float axisThreshold = 0.5f;   // 이 이상 기울어야 켜짐 (대각선 줄이기)
    [SerializeField] private float fadeSpeed = 60f;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        characterPlayer = GetComponent<CharacterPlayer>();
    }

    public void Start()
    {
        systems = new ParticleSystem[] { up, down, left, right };
        maxRates = new float[systems.Length];
        currentRates = new float[systems.Length];

        for (int i = 0; i < systems.Length; i++)
        {
            var emission = systems[i].emission;
            maxRates[i] = emission.rateOverTime.constant;   // 원래 양 기억
            emission.rateOverTime = 0f;                     // 처음엔 안 나오게
            systems[i].Play();                              // 항상 켜두고 양만 조절
        }
    }

    private void Update()       
    {
        Vector3 move = playerInput.Move;
        bool canMove = !characterPlayer.GameManager.IsModifyMode && move.magnitude > deadZone;   // 편집 모드면 전부 끄기

        // 월드 이동 방향 → 우주선 기준 방향
        Vector3 local = transform.InverseTransformDirection(move).normalized;

        bool[] on =
        {
        canMove && local.z < -axisThreshold,   // 뒤로 이동 → Up(앞) 분사구
        canMove && local.z >  axisThreshold,          // 앞으로 이동 → Down(뒤) 분사구
        canMove && local.x >  axisThreshold,   // 오른쪽 이동 → Left 분사구
        canMove && local.x < -axisThreshold,   // 왼쪽 이동 → Right 분사구
        };

        for (int i = 0; i < systems.Length; i++)
        {
            float target = on[i] ? maxRates[i] : 0f;
            currentRates[i] = Mathf.MoveTowards(currentRates[i], target, fadeSpeed * Time.deltaTime);
            var emission = systems[i].emission;
            emission.rateOverTime = currentRates[i];
        }

    }


    
}