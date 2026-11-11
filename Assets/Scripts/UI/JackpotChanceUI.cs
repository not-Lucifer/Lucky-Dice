using TMPro;
using UnityEngine;

public class JackpotChanceUI : MonoBehaviour
{
    private const string CHANCE_TEXT_PREFIX = "JACKPOT CHANCE ";
    private const string CHANCE_TEXT_SUFFIX = "%";

    [SerializeField] private TextMeshProUGUI chanceText;

    private void Update()
    {
        //the chance is 0 to 1, times 100 makes it a percentage. It goes up with every kill and with every repeated roll
        int chancePercent = Mathf.RoundToInt(DiceManager.Instance.GetJackpotChanceNormalized() * 100f);
        chanceText.text = CHANCE_TEXT_PREFIX + chancePercent + CHANCE_TEXT_SUFFIX;
    }
}
