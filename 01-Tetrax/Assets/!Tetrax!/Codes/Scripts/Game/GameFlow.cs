using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameFlow : MonoBehaviour
{
    [SerializeField] private GameObject GameOverPanel;
    [SerializeField] private GameObject PausePanel;
    [SerializeField] private Piece piece;

    bool isPaused = false;
    bool isGameOver = false;

    void Start()
    {
        if (piece != null)
        {
            piece.OnGameOver += OnGameOver;
        }

    }
    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Pause();
        }
    }
    private void OnDestroy()
    {
        Time.timeScale = 1f;

        if (piece != null)
        {
            piece.OnGameOver -= OnGameOver;
        }
    }
    private void OnGameOver()
    {
        if (ScoreManager.Instance.Score > PlayerPrefs.GetInt("HighScore", 0))
        {
            PlayerPrefs.SetInt("HighScore", ScoreManager.Instance.Score);
            PlayerPrefs.Save();
        }
        GameOverPanel.SetActive(true);
        isGameOver = true;
    }
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void ToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void Pause()
    {
        if (isGameOver) return;
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        PausePanel.SetActive(isPaused);
    }
}
