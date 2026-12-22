using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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

    private void Start()
    {
        SetupMenuQuitButton();
    }

    private void SetupMenuQuitButton()
    {
        if (menuPanel == null)
        {
            return;
        }

        MenuCursor menuCursor = menuPanel.GetComponentInChildren<MenuCursor>(true);
        Button[] existingItems = menuCursor != null ? menuCursor.Items : menuPanel.GetComponentsInChildren<Button>(true);
        if (existingItems == null || existingItems.Length == 0)
        {
            return;
        }

        Button helpBtn = null;
        Button prevBtn = null;
        for (int i = 0; i < existingItems.Length; i++)
        {
            Button b = existingItems[i];
            if (b == null) continue;
            if (b.name.IndexOf("quit", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return;
            }
            TMP_Text lbl = b.GetComponentInChildren<TMP_Text>(true);
            string labelText = lbl != null ? lbl.text : b.name;
            if (labelText.IndexOf("help", StringComparison.OrdinalIgnoreCase) >= 0 ||
                b.name.IndexOf("help", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                helpBtn = b;
                if (i > 0) prevBtn = existingItems[i - 1];
            }
        }

        if (helpBtn == null)
        {
            helpBtn = existingItems[existingItems.Length - 1];
            if (existingItems.Length > 1) prevBtn = existingItems[existingItems.Length - 2];
        }

        GameObject quitObj = Instantiate(helpBtn.gameObject, helpBtn.transform.parent);
        quitObj.name = "QuitButton";
        quitObj.transform.SetSiblingIndex(helpBtn.transform.GetSiblingIndex() + 1);

        RectTransform helpRect = helpBtn.GetComponent<RectTransform>();
        RectTransform quitRect = quitObj.GetComponent<RectTransform>();
        LayoutGroup layout = helpBtn.transform.parent.GetComponent<LayoutGroup>();

        if (layout == null && helpRect != null && quitRect != null)
        {
            float deltaY = -(helpRect.sizeDelta.y + 20f);
            if (prevBtn != null)
            {
                RectTransform prevRect = prevBtn.GetComponent<RectTransform>();
                if (prevRect != null)
                {
                    float diff = helpRect.anchoredPosition.y - prevRect.anchoredPosition.y;
                    if (Mathf.Abs(diff) > 1f)
                    {
                        deltaY = diff;
                    }
                }
            }
            quitRect.anchoredPosition = new Vector2(helpRect.anchoredPosition.x, helpRect.anchoredPosition.y + deltaY);

            RectTransform cardRect = helpBtn.transform.parent.GetComponent<RectTransform>();
            if (cardRect != null && cardRect.anchorMin.y == cardRect.anchorMax.y)
            {
                float extraHeight = Mathf.Abs(deltaY);
                cardRect.sizeDelta = new Vector2(cardRect.sizeDelta.x, cardRect.sizeDelta.y + extraHeight);

                float shiftY = extraHeight * 0.5f;
                for (int c = 0; c < cardRect.childCount; c++)
                {
                    RectTransform childRt = cardRect.GetChild(c) as RectTransform;
                    if (childRt != null)
                    {
                        childRt.anchoredPosition = new Vector2(childRt.anchoredPosition.x, childRt.anchoredPosition.y + shiftY);
                    }
                }
            }
        }

        TMP_Text helpLabel = helpBtn.GetComponentInChildren<TMP_Text>(true);
        TMP_Text quitLabel = quitObj.GetComponentInChildren<TMP_Text>(true);
        string helpText = helpLabel != null ? helpLabel.text.Trim() : "Help";
        bool isUpper = helpText.Length > 0 && helpText == helpText.ToUpperInvariant();
        if (quitLabel != null)
        {
            quitLabel.text = isUpper ? "QUIT" : "Quit";
        }

        Button quitBtn = quitObj.GetComponent<Button>();
        if (quitBtn != null)
        {
            quitBtn.onClick = new Button.ButtonClickedEvent();
            quitBtn.onClick.AddListener(OnQuitClicked);

            if (menuCursor != null)
            {
                menuCursor.AddItem(quitBtn);
            }
        }
    }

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
                    int maxDucklings = GameManager.Instance.MaxDucklingCount;
                    finalDucklingsText.text = $"Ducklings: {maxDucklings}";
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

    public void OnQuitClicked()
    {
        Application.Quit();
    }
}
