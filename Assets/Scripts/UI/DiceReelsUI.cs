using TMPro;
using UnityEngine;

public class DiceReelsUI : MonoBehaviour
{
    private const string EMPTY_REEL_TEXT = "-";
    private const string DAMAGE_TEXT_SUFFIX = " DMG";

    [SerializeField] private TextMeshProUGUI[] reelTextArray;
    [SerializeField] private TextMeshProUGUI luckyNumberText;
    [SerializeField] private TextMeshProUGUI damageText;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color luckyNumberColor = Color.yellow;
    [SerializeField] private float normalDamageFontSize = 44f;
    [SerializeField] private float luckyNumberDamageFontSize = 68f;

    private void Start()
    {
        DiceManager.Instance.OnDiceRolled += DiceManager_OnDiceRolled;
        Player.Instance.OnAttackFired += Player_OnAttackFired;

        luckyNumberText.text = DiceManager.Instance.GetLuckyNumber().ToString();
        luckyNumberText.color = luckyNumberColor;

        foreach (TextMeshProUGUI reelText in reelTextArray)
        {
            reelText.text = EMPTY_REEL_TEXT;
            reelText.color = normalColor;
        }
        damageText.text = "";
    }

    private void DiceManager_OnDiceRolled(object sender, DiceManager.OnDiceRolledEventArgs e)
    {
        //move the older rolls one reel to the left, the newest roll goes on the last reel
        for (int i = 0; i < reelTextArray.Length - 1; i++)
        {
            reelTextArray[i].text = reelTextArray[i + 1].text;
            reelTextArray[i].color = reelTextArray[i + 1].color;
        }

        TextMeshProUGUI newestReelText = reelTextArray[reelTextArray.Length - 1];
        newestReelText.text = e.diceNumber.ToString();

        //rolling the Lucky Number is the theme of the jam, so it gets its own colour and a bigger damage number
        if (e.isLuckyNumber)
        {
            newestReelText.color = luckyNumberColor;
            damageText.color = luckyNumberColor;
            damageText.fontSize = luckyNumberDamageFontSize;
        }
        else
        {
            newestReelText.color = normalColor;
            damageText.color = normalColor;
            damageText.fontSize = normalDamageFontSize;
        }
    }

    private void Player_OnAttackFired(object sender, Player.OnAttackFiredEventArgs e)
    {
        damageText.text = e.damage + DAMAGE_TEXT_SUFFIX;
    }
}
