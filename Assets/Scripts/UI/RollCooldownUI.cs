using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RollCooldownUI : MonoBehaviour
{
    private const string ROLL_READY_TEXT = "ROLL [R]";
    private const string ROLL_COOLDOWN_TEXT_PREFIX = "NEXT ROLL ";

    [SerializeField] private TextMeshProUGUI countdownText;
    [SerializeField] private Image cooldownBarImage;

    private void Update()
    {
        if (DiceManager.Instance.IsRollReady())
        {
            countdownText.text = ROLL_READY_TEXT;
        }
        else
        {
            countdownText.text = ROLL_COOLDOWN_TEXT_PREFIX + DiceManager.Instance.GetRollCooldownTimer().ToString("F1"); //F1 = one decimal place, like 1.4
        }

        //fillAmount goes 0 to 1 on an Image set to Filled. The bar is empty right after a roll and full when the die is ready
        cooldownBarImage.fillAmount = 1f - DiceManager.Instance.GetRollCooldownTimerNormalized();
    }
}
