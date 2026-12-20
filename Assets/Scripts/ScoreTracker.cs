using UnityEngine;

public class ScoreTracker : MonoBehaviour
{
    private const string HighScoreKey = "HighScore";

    [SerializeField] private Transform playerTransform;

    private float startZ;
    private bool highScoreChecked;

    public int Score { get; private set; }
    public int HighScore { get; private set; }

    private void Start()
    {
        HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        highScoreChecked = false;

        if (playerTransform == null)
        {
            Debug.LogError("ScoreTracker: Assign playerTransform in the Inspector.");
            enabled = false;
            return;
        }

        startZ = playerTransform.position.z;
        Score = 0;
    }

    private void Update()
    {
        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.CurrentState == GameManager.GameState.GameOver)
            {
                if (!highScoreChecked)
                {
                    highScoreChecked = true;
                    if (Score > HighScore)
                    {
                        HighScore = Score;
                        PlayerPrefs.SetInt(HighScoreKey, HighScore);
                        PlayerPrefs.Save();
                    }
                }
                return;
            }

            if (!GameManager.Instance.IsPlaying)
            {
                return;
            }
        }

        if (playerTransform == null)
        {
            return;
        }

        float distance = Mathf.Max(0f, playerTransform.position.z - startZ);
        Score = Mathf.FloorToInt(distance);
    }
}
