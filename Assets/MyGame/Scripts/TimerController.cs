using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Runtime.CompilerServices;

public class TimerController : MonoBehaviour
{
    public float Timer;
    public Text TimerText;
    bool IsWined;
    void Update()
    {
        if (Timer > 0.1f)
        {
            Timer -= Time.deltaTime;
        }
        float minutes = Mathf.FloorToInt(Timer / 60);
        float seconds = Mathf.Round(60 - ((minutes+1) * 60 - Timer));
        TimerText.text = ($"{minutes}:{seconds}");

        if ( Timer <= 0 && !IsWined)
        {
            IsWined = true;
            RoundController.Instance.Win();
        }
    }
}
