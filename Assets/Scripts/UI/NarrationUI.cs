using System;
using TMPro;
using UnityEngine;

public class NarrationUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI narrationText;
    [SerializeField] private string introLine;
    [SerializeField] private string[] luckyNumberChangedLineArray;
    [SerializeField] private string[] jackpotLineArray;
    [SerializeField] private string controlsHintLine;
    [SerializeField] private float narrationTimerMAX = 4f;
    [SerializeField] private float controlsHintTimerMAX = 8f; //longer than a story line, there are several controls to read

    private float narrationTimer;
    private bool hasShownControlsHint;

    private void Start()
    {
        DiceManager.Instance.OnLuckyNumberChanged += DiceManager_OnLuckyNumberChanged;
        JackpotManager.Instance.OnRewardChosen += JackpotManager_OnRewardChosen;
        LuckyDiceGameManager.Instance.OnStateChanged += LuckyDiceGameManager_OnStateChanged;

        //the story so far, shown while the start countdown runs
        ShowLine(introLine);
    }

    private void LuckyDiceGameManager_OnStateChanged(object sender, EventArgs e)
    {
        //once, when the countdown ends, so a new player knows the controls without reading the main menu
        if (LuckyDiceGameManager.Instance.IsGamePlaying() && !hasShownControlsHint)
        {
            hasShownControlsHint = true;
            ShowLine(controlsHintLine, controlsHintTimerMAX);
        }
    }

    private void Update()
    {
        //Update only runs while this object is active, so the timer only counts while a line is on screen
        narrationTimer -= Time.deltaTime;
        if (narrationTimer <= 0f)
        {
            Hide();
        }
    }

    private void DiceManager_OnLuckyNumberChanged(object sender, EventArgs e)
    {
        ShowRandomLine(luckyNumberChangedLineArray);
    }

    private void JackpotManager_OnRewardChosen(object sender, JackpotManager.OnRewardChosenEventArgs e)
    {
        ShowRandomLine(jackpotLineArray);
    }

    private void ShowRandomLine(string[] lineArray)
    {
        //a different line each time, so the narration does not repeat itself every minute
        ShowLine(lineArray[UnityEngine.Random.Range(0, lineArray.Length)]);
    }

    private void ShowLine(string line)
    {
        ShowLine(line, narrationTimerMAX);
    }

    private void ShowLine(string line, float showTimerMAX)
    {
        narrationText.text = line;
        narrationTimer = showTimerMAX;

        Show();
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
