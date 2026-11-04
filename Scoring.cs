using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public Player player;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public float pointsPerUnit = 1f;

    float startX;
    int score;
    int highScore;
    bool saved;

    void Start()
    {
        startX = player.transform.position.x;
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "Best: " + highScore;
    }

    void Update()
    {
        if (player.gameOver)
        {
            if (!saved)
            {
                saved = true;
                if (score > highScore)
                {
                    highScore = score;
                    PlayerPrefs.SetInt("HighScore", highScore);
                    PlayerPrefs.Save();
                    highScoreText.text = "Best: " + highScore;
                }
            }
            return;
        }

        score = Mathf.FloorToInt((player.transform.position.x - startX) * pointsPerUnit);
        scoreText.text = "Score: " + score;

        if (score > highScore)
        {
            highScoreText.text = "Best: " + score;
        }
    }

    public int GetScore()
    {
        return score;
    }
}
