using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class UIManager : MonoBehaviour
{

    public static UIManager Instance { get; private set; }

    [SerializeField] private Image hpBar;
    [SerializeField] private TMP_Text hpText;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void UpdateHP(float current, float max)
    {
        hpText.text = $"{current}/{max}";
        hpBar.fillAmount = current / max;
    }
}
