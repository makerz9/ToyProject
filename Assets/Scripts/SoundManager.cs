using UnityEngine;
using System.Collections.Generic;

public enum SfxType          // 효과음 이름 목록 (추가할 때 여기에 한 줄)
{
    None,
    GunShoot,
    GunHit,
    CannonShoot,
    CannonHit,
    LaserShoot,
    LaserHit,
    Saw,
    SawHit,
    BuildMode,
    WeaponSetting,
    StageClear,
    PortalWarp,
    EnemyCrawlerAttack,
    EnemyCrawlerDie,
    EnemySeekerAttack,
    EnemySeekerProjectileHit,
    EnemySeekerDie,
    DieExplosion,
}

[System.Serializable]
public class SfxEntry
{
    public SfxType Type;
    public AudioClip audioclip;
    [Range(0f, 1f)] public float volume = 1f;
    public float minInterval = 0.1f;          // 같은 소리 최소 간격 (초)
}

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Speakers")]
    [SerializeField] private AudioSource sfxSource;      // 효과음 스피커 1개
    [SerializeField] private AudioSource bgmSource;      // BGM 스피커 1개 (Loop ✅)

    [Header("SFX")]
    [SerializeField] private SfxEntry[] sfxList;         // Inspector에서 type + clip 짝지어 넣기
    [Range(0f, 1f)][SerializeField] private float sfxMasterVolume = 1f;   // 효과음 전체 볼륨

    [Header("BGM")]
    [Range(0f, 1f)][SerializeField] private float bgmMasterVolume = 0.5f; // BGM 전체 볼륨

    private Dictionary<SfxType, SfxEntry> sfxTable;
    private Dictionary<SfxType, float> lastPlayTime = new Dictionary<SfxType, float>();  // 마지막 재생 시간
    private float currentTrackVolume = 1f;               // 지금 곡 자체 볼륨

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        sfxTable = new Dictionary<SfxType, SfxEntry>();
        foreach (var item in sfxList)
        {
            sfxTable[item.Type] = item;
        }

        // BGM은 소리가 많아져도 안 잘리게 최우선 (0이 가장 높음)
        if (bgmSource != null) bgmSource.priority = 0;

        ApplyBGMVolume();
    }

    // Play 중 Inspector에서 볼륨 바꾸면 바로 반영
    private void OnValidate()
    {
        if (bgmSource != null) ApplyBGMVolume();
    }

    // ───────── SFX ─────────
    public void PlaySFX(SfxType type)
    {
        if (type == SfxType.None) return;

        if (!sfxTable.TryGetValue(type, out SfxEntry e) || e.audioclip == null)
        {
            Debug.LogWarning($"효과음 없음: {type}");
            return;
        }

        // 같은 소리가 minInterval 안에 또 오면 무시 (겹침 방지)
        if (lastPlayTime.TryGetValue(type, out float last) &&
            Time.unscaledTime - last < e.minInterval)
        {
            return;
        }
        lastPlayTime[type] = Time.unscaledTime;

        sfxSource.PlayOneShot(e.audioclip, e.volume * sfxMasterVolume);
    }

    public void SetSFXVolume(float volume)
    {
        sfxMasterVolume = Mathf.Clamp01(volume);
    }

    // ───────── BGM ─────────
    // trackVolume: 곡마다 크기 맞추는 값 (안 넣으면 1)
    public void PlayBGM(AudioClip clip, float trackVolume = 1f)
    {
        currentTrackVolume = trackVolume;
        ApplyBGMVolume();

        if (bgmSource.clip == clip && bgmSource.isPlaying) return;   // 이미 같은 곡 재생 중이면 무시
        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    // 옵션 슬라이더 등에서 호출 (0 ~ 1)
    public void SetBGMVolume(float volume)
    {
        bgmMasterVolume = Mathf.Clamp01(volume);
        ApplyBGMVolume();
    }

    private void ApplyBGMVolume()
    {
        bgmSource.volume = currentTrackVolume * bgmMasterVolume;
    }
}