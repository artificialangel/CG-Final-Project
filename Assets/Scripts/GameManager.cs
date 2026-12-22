using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Menu,
        Playing,
        GameOver
    }

    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; } = GameState.Menu;
    public bool IsPlaying => CurrentState == GameState.Playing;
    public int DucklingCount { get; private set; }
    public int MaxDucklingCount { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        CurrentState = GameState.Menu;
    }

    public void StartGame()
    {
        if (CurrentState == GameState.Playing)
        {
            return;
        }

        MaxDucklingCount = 0;
        CurrentState = GameState.Playing;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SetDucklingCount(int count)
    {
        DucklingCount = Mathf.Max(0, count);
        if (DucklingCount > MaxDucklingCount)
        {
            MaxDucklingCount = DucklingCount;
        }
        Debug.Log($"Ducklings: {DucklingCount}");
    }

    public void EndGame()
    {
        if (CurrentState == GameState.GameOver)
        {
            return;
        }

        CurrentState = GameState.GameOver;
        Debug.Log("Game Over");
    }
}
