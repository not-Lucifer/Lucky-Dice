using TMPro;
using UnityEngine;

public class GamePlayingClockUI : MonoBehaviour
{
    private const string CLOCK_TEXT_PREFIX = "DAWN IN ";

    [SerializeField] private TextMeshProUGUI clockText;

    private void Update()
    {
        int secondsLeft = Mathf.CeilToInt(LuckyDiceGameManager.Instance.GetGamePlayingTimer());

        //int / 60 gives the whole minutes, % 60 gives the seconds that are left over. "00" pads 5 to 05
        clockText.text = CLOCK_TEXT_PREFIX + (secondsLeft / 60) + ":" + (secondsLeft % 60).ToString("00");
    }
}
