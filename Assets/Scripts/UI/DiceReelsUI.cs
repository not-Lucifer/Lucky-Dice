using TMPro;
using UnityEngine;

public class DiceReelsUI : MonoBehaviour
{
    private const string DAMAGE_TEXT_SUFFIX = " DMG";
    private const string RAPID_FIRE_TEXT = "\n<size=45%>RAPID FIRE</size>"; //\n is a new line, <size> is a TextMeshPro rich text tag that makes this line smaller

    [SerializeField] private DiceFaceUI[] reelDiceFaceArray;
    [SerializeField] private TextMeshProUGUI damageText;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color luckyNumberColor = Color.yellow;
    [SerializeField] private Color emptyDiceColor = Color.gray;
    [SerializeField] private float normalDamageFontSize = 44f;
    [SerializeField] private float luckyNumberDamageFontSize = 68f;

    private void Start()
    {
        DiceManager.Instance.OnDiceRolled += DiceManager_OnDiceRolled;
        Player.Instance.OnAttackFired += Player_OnAttackFired;

        //before the first roll every reel shows a die with no pips
        foreach (DiceFaceUI reelDiceFace in reelDiceFaceArray)
        {
            reelDiceFace.SetDiceNumber(0);
            reelDiceFace.SetColor(emptyDiceColor);
        }
        damageText.text = "";
    }

    private void DiceManager_OnDiceRolled(object sender, DiceManager.OnDiceRolledEventArgs e)
    {
        //move the older rolls one reel to the left, the newest roll goes on the last reel
        for (int i = 0; i < reelDiceFaceArray.Length - 1; i++)
        {
            reelDiceFaceArray[i].SetDiceNumber(reelDiceFaceArray[i + 1].GetDiceNumber());
            reelDiceFaceArray[i].SetColor(reelDiceFaceArray[i + 1].GetColor());
        }

        //only the newest die tumbles, the older ones just slide over
        DiceFaceUI newestReelDiceFace = reelDiceFaceArray[reelDiceFaceArray.Length - 1];
        newestReelDiceFace.RollToDiceNumber(e.diceNumber);

        //rolling the Lucky Number is the theme of the jam, so it gets its own colour and a bigger damage number
        if (e.isLuckyNumber)
        {
            newestReelDiceFace.SetColor(luckyNumberColor);
            damageText.color = luckyNumberColor;
            damageText.fontSize = luckyNumberDamageFontSize;
        }
        else
        {
            newestReelDiceFace.SetColor(normalColor);
            damageText.color = normalColor;
            damageText.fontSize = normalDamageFontSize;
        }
    }

    private void Player_OnAttackFired(object sender, Player.OnAttackFiredEventArgs e)
    {
        damageText.text = e.damage + DAMAGE_TEXT_SUFFIX;

        if (e.isLuckyFireRateBonusActive)
        {
            damageText.text += RAPID_FIRE_TEXT;
        }
    }
}
