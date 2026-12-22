using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI linesText;
    private void Start()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged += UpdateScoreText;
            ScoreManager.Instance.OnLevelChanged += UpdateLevelText;
            ScoreManager.Instance.OnLinesChanged += UpdateLinesText;

        }
    }
    private void OnDestroy()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged -= UpdateScoreText;
            ScoreManager.Instance.OnLevelChanged -= UpdateLevelText;
            ScoreManager.Instance.OnLinesChanged -= UpdateLinesText;
        }
    }
    private void UpdateScoreText(int score)
    {
        scoreText.text = "Score: " + score.ToString();
    }
    private void UpdateLinesText(int lines)
    {
        linesText.text = "Lines: " + lines.ToString();
    }
    private void UpdateLevelText(int level)
    {
        levelText.text = "Level: " + level.ToString();
    }

}