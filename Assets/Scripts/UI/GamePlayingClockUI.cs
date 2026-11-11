using TMPro;
using UnityEngine;

public class GamePlayingClockUI : MonoBehaviour
{
    private const string CLOCK_TEXT_PREFIX = "TIME ";

    [SerializeField] private TextMeshProUGUI clockText;

    private void Update()
    {
        int seconds = Mathf.FloorToInt(LuckyDiceGameManager.Instance.GetGamePlayingTimer()); //time survived so far

        //int / 60 gives the whole minutes, % 60 gives the leftover seconds. "00" pads 5 to 05
        clockText.text = CLOCK_TEXT_PREFIX + (seconds / 60) + ":" + (seconds % 60).ToString("00");
    }
}
