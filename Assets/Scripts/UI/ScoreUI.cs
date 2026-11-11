using System;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    private const string SCORE_TEXT_PREFIX = "SCORE ";

    [SerializeField] private TextMeshProUGUI scoreText;

    private void Start()
    {
        ScoreManager.Instance.OnScoreChanged += ScoreManager_OnScoreChanged;

        UpdateVisual();
    }

    private void ScoreManager_OnScoreChanged(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        scoreText.text = SCORE_TEXT_PREFIX + ScoreManager.Instance.GetScore();
    }
}
