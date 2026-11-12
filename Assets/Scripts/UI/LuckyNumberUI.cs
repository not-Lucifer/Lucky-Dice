using System;
using TMPro;
using UnityEngine;

public class LuckyNumberUI : MonoBehaviour
{
    private const string TIMER_TEXT_PREFIX = "CHANGES IN ";

    [SerializeField] private DiceFaceUI luckyDiceFace;
    [SerializeField] private TextMeshProUGUI timerText;

    private void Start()
    {
        DiceManager.Instance.OnLuckyNumberChanged += DiceManager_OnLuckyNumberChanged;

        UpdateVisual();
    }

    private void Update()
    {
        //CeilToInt rounds up, so the text shows 60 down to 1 and never sits on 0
        timerText.text = TIMER_TEXT_PREFIX + Mathf.CeilToInt(DiceManager.Instance.GetLuckyNumberTimer());
    }

    private void DiceManager_OnLuckyNumberChanged(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        //the lucky die tumbles at the start of the run and every time the Lucky Number changes
        luckyDiceFace.RollToDiceNumber(DiceManager.Instance.GetLuckyNumber());
    }
}
