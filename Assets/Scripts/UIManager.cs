using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private TMP_Text ducklingsText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private ScoreTracker scoreTracker;

    [Header("Panels")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject helpPanel;

    [Header("Game Over")]
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text finalDucklingsText;
    [SerializeField] private TMP_Text gameOverBestText;

    [Header("Menu")]
    [SerializeField] private TMP_Text menuBestText;

    private bool isHelpOpen;

    private void Update()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        GameManager.GameState state = GameManager.Instance.CurrentState;
        int count = GameManager.Instance.DucklingCount;
        int score = scoreTracker != null ? scoreTracker.Score : 0;
        int best = scoreTracker != null ? scoreTracker.HighScore : 0;

        if (ducklingsText != null)
        {
            ducklingsText.text = $"Ducklings: {count}";
        }

        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }

        if (menuBestText != null)
        {
            menuBestText.text = $"Best: {best}";
        }

        if (menuPanel != null)
        {
            menuPanel.SetActive(state == GameManager.GameState.Menu && !isHelpOpen);
        }

        if (helpPanel != null)
        {
            helpPanel.SetActive(state == GameManager.GameState.Menu && isHelpOpen);
        }

        if (gameOverPanel != null)
        {
            bool showGameOver = state == GameManager.GameState.GameOver;
            gameOverPanel.SetActive(showGameOver);

            if (showGameOver)
            {
                if (finalScoreText != null)
                {
                    finalScoreText.text = $"Score: {score}";
                }

                if (finalDucklingsText != null)
                {
                    finalDucklingsText.text = $"Ducklings: {count}";
                }

                if (gameOverBestText != null)
                {
                    gameOverBestText.text = $"Best: {best}";
                }
            }
        }
    }

    public void OnStartClicked()
    {
        isHelpOpen = false;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
    }

    public void OnRestartClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartGame();
        }
    }

    public void OnHelpClicked()
    {
        isHelpOpen = true;
    }

    public void OnCloseHelpClicked()
    {
        isHelpOpen = false;
    }
}
