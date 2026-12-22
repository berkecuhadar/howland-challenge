using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI linesText;

    [SerializeField] private TextMeshProUGUI chargeText;
    [SerializeField] private Image chargeBar;
    private void Start()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged += UpdateScoreText;
            ScoreManager.Instance.OnLevelChanged += UpdateLevelText;
            ScoreManager.Instance.OnLinesChanged += UpdateLinesText;
            ScoreManager.Instance.OnChargeChanged += UpdateCharge;
            UpdateScoreText(ScoreManager.Instance.Score);
            UpdateLevelText(ScoreManager.Instance.Level);
            UpdateLinesText(ScoreManager.Instance.Lines);
            UpdateCharge(ScoreManager.Instance.Charge);
        }
    }
    private void OnDestroy()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged -= UpdateScoreText;
            ScoreManager.Instance.OnLevelChanged -= UpdateLevelText;
            ScoreManager.Instance.OnLinesChanged -= UpdateLinesText;
            ScoreManager.Instance.OnChargeChanged -= UpdateCharge;
        }
    }
    private void UpdateScoreText(int score)
    {
        scoreText.text = score.ToString();
    }
    private void UpdateLinesText(int lines)
    {
        linesText.text = lines.ToString();
    }
    private void UpdateLevelText(int level)
    {
        levelText.text = level.ToString();
    }
    private void UpdateCharge(int charge)
    {
        chargeBar.fillAmount = charge / 5f;
        chargeText.gameObject.SetActive(charge == 5);
    }

}