using TMPro;
using UnityEngine;

public class SoundManager : MonoBehaviour
{

    public static SoundManager Instance { get; private set; }

    [SerializeField] private AudioSource[] sfxFile;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        
    }



    public void PlaySFX(string sfxName)
    {
        if(sfxName == "GunFire")
        {

        }
        else if (sfxName == "GunFire")
        {

        }
        else
        {
            Debug.Log("해당효과음없음");
        }

    }

    public void PlayBGM(string bgmName)
    {
        if (bgmName == "GunFire")
        {

        }
        else if (bgmName == "GunFire")
        {

        }
        else
        {
            Debug.Log("해당음악없음");
        }
    }
}
