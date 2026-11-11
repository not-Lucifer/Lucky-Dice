using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    private const string RUN_WON_TEXT = "DAWN! YOU SURVIVED";
    private const string RUN_LOST_TEXT = "GAME OVER";
    private const string SCORE_TEXT_PREFIX = "SCORE ";
    private const string HIGH_SCORE_TEXT_PREFIX = "HIGH SCORE ";

    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    private void Awake()
    {
        restartButton.onClick.AddListener(() =>
        {
            Loader.Load(Loader.Scene.GameScene); //loading the scene again resets everything in it
        });
        mainMenuButton.onClick.AddListener(() =>
        {
            Loader.Load(Loader.Scene.MainMenuScene);
        });
    }

    private void Start()
    {
        LuckyDiceGameManager.Instance.OnStateChanged += LuckyDiceGameManager_OnStateChanged;

        Hide();
    }

    private void LuckyDiceGameManager_OnStateChanged(object sender, EventArgs e)
    {
        if (LuckyDiceGameManager.Instance.IsGameOver())
        {
            if (LuckyDiceGameManager.Instance.IsRunWon())
            {
                titleText.text = RUN_WON_TEXT;
            }
            else
            {
                titleText.text = RUN_LOST_TEXT;
            }
            scoreText.text = SCORE_TEXT_PREFIX + ScoreManager.Instance.GetScore();
            highScoreText.text = HIGH_SCORE_TEXT_PREFIX + ScoreManager.Instance.GetHighScore();

            Show();
        }
        else
        {
            Hide();
        }
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
