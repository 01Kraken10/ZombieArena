using UnityEngine;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public float CurrentScore;
    public Text ScoreText;

    private float scoreMultiplier = 1f;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void AddScore(float AddedScore)
    {
        CurrentScore += (AddedScore * scoreMultiplier);
        ScoreText.text = CurrentScore.ToString("0");
    }
}
