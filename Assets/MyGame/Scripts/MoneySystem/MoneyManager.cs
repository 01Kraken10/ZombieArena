using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager instance;
    public int Money;
    public Text MoneyText;
    public float TextSpeed;
    float CurrentMoney;
    public float MoneyMultiplyer;
    public float MoneyEventDuration;
    bool isMoneyEvent;
    float MoneyEventTimer;
    public Volume globalVolume;
    Vignette vignette;
    float vignetteValue;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }
    private void Update()
    {
        if(MoneyText != null)
        {
            if (CurrentMoney < (float) Money)
            {
                CurrentMoney += Time.deltaTime * TextSpeed;
            }
            else if (CurrentMoney > (float)Money)
            {
                CurrentMoney -= Time.deltaTime * TextSpeed;
            }
            MoneyText.text = Mathf.Round(CurrentMoney).ToString();
        }
    
        if(isMoneyEvent)
        {
            if (MoneyEventTimer > 0)
            {
                globalVolume.profile.TryGet<Vignette>(out vignette);
                vignetteValue = Mathf.Lerp(vignetteValue, 0.5f, 0.1f);
                vignette.intensity.value = vignetteValue;
                    
                MoneyEventTimer -= Time.deltaTime;
                MoneyMultiplyer = 2;
            }
            else
            {
                isMoneyEvent = false;
                
                MoneyMultiplyer = 1;
            }
        }
        else
        {
            globalVolume.profile.TryGet<Vignette>(out vignette);
            vignetteValue = Mathf.Lerp(vignetteValue, 0f, 0.01f);
            vignette.intensity.value = vignetteValue;
        }
    }
    public void AddMoney(int AddedMoney)
    {
        Money += (AddedMoney * (int)MoneyMultiplyer);
    }
    public void MoneyEvent()
    {
        isMoneyEvent = true;
        MoneyMultiplyer = 2;
        MoneyEventTimer = MoneyEventDuration;
    }
}
