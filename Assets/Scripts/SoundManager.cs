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

}

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }
    [SerializeField] private AudioSource sfxSource;      // 효과음 스피커 1개
    [SerializeField] private AudioSource bgmSource;      // BGM 스피커 1개 (Loop )
    [SerializeField] private SfxEntry[] sfxList;         // Inspector에서 type + clip 짝지어 넣기

    private Dictionary<SfxType, SfxEntry> sfxTable;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        ///

        sfxTable = new Dictionary<SfxType, SfxEntry>();
        foreach (var item in sfxList)
        {
            sfxTable[item.Type] = item;
        }
    }


    public void PlaySFX(SfxType type)
    {
        if(!sfxTable.TryGetValue(type, out SfxEntry e) || e.audioclip == null)
        {
            Debug.LogWarning($"효과음 없음: {type}");
            return;
        }
        sfxSource.PlayOneShot(e.audioclip, e.volume);
    }

    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource.clip == clip) return;               // 이미 같은 곡이면 무시
        bgmSource.clip = clip;
        bgmSource.Play();
    }
}
