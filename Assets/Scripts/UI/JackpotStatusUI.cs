using TMPro;
using UnityEngine;

public class JackpotStatusUI : MonoBehaviour
{
    private const string CRITICAL_TEXT_PREFIX = "CRITICAL HIT ";
    private const string DEBUFF_TEXT_PREFIX = "ENEMIES DEBUFFED ";
    private const string TOKEN_TEXT_PREFIX = "[X] JACKPOT x";

    [SerializeField] private TextMeshProUGUI criticalText;
    [SerializeField] private TextMeshProUGUI debuffText;
    [SerializeField] private TextMeshProUGUI tokenText;

    private void Update()
    {
        //each line is only visible while it has something to say
        if (JackpotManager.Instance.IsCriticalActive())
        {
            criticalText.gameObject.SetActive(true);
            criticalText.text = CRITICAL_TEXT_PREFIX + JackpotManager.Instance.GetCriticalTimer().ToString("F1");
        }
        else
        {
            criticalText.gameObject.SetActive(false);
        }

        if (JackpotManager.Instance.IsDebuffActive())
        {
            debuffText.gameObject.SetActive(true);
            debuffText.text = DEBUFF_TEXT_PREFIX + JackpotManager.Instance.GetDebuffTimer().ToString("F1");
        }
        else
        {
            debuffText.gameObject.SetActive(false);
        }

        if (JackpotManager.Instance.GetJackpotTokens() > 0)
        {
            tokenText.gameObject.SetActive(true);
            tokenText.text = TOKEN_TEXT_PREFIX + JackpotManager.Instance.GetJackpotTokens();
        }
        else
        {
            tokenText.gameObject.SetActive(false);
        }
    }
}
