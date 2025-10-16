using UnityEngine;

public class RoundController : MonoBehaviour
{
    public static RoundController Instance;
    public Transform WinPanel, LosePanel;
    private void Awake()
    {
        Time.timeScale = 1f;
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    public void Win()
    {
        Time.timeScale = 0f;
        WinPanel.localScale = Vector3.one;
    }
    public void Lose()
    {
        Time.timeScale = 0f;
        LosePanel.localScale = Vector3.one;
    }
}
