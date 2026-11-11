using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public event EventHandler OnScoreChanged;

    private const string PLAYER_PREFS_HIGH_SCORE = "HighScore";

    private int score;
    private int highScore;

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than one ScoreManager instance");
        }
        Instance = this;

        highScore = GetSavedHighScore();
    }

    private void Start()
    {
        Enemy.OnAnyEnemyKilled += Enemy_OnAnyEnemyKilled;
        LuckyDiceGameManager.Instance.OnStateChanged += LuckyDiceGameManager_OnStateChanged;
    }

    private void Enemy_OnAnyEnemyKilled(object sender, Enemy.OnAnyEnemyKilledEventArgs e)
    {
        score += e.scoreValue;
        if (score > highScore)
        {
            highScore = score;
        }

        OnScoreChanged?.Invoke(this, EventArgs.Empty);
    }

    private void LuckyDiceGameManager_OnStateChanged(object sender, EventArgs e)
    {
        if (LuckyDiceGameManager.Instance.IsGameOver())
        {
            //PlayerPrefs keeps small values on the player's machine (in the browser storage for WebGL) between runs
            PlayerPrefs.SetInt(PLAYER_PREFS_HIGH_SCORE, highScore);
            PlayerPrefs.Save();
        }
    }

    public int GetScore()
    {
        return score;
    }

    public int GetHighScore()
    {
        return highScore;
    }

    public static int GetSavedHighScore()
    {
        //static so the main menu can read it without a ScoreManager in its scene
        return PlayerPrefs.GetInt(PLAYER_PREFS_HIGH_SCORE, 0);
    }
}
