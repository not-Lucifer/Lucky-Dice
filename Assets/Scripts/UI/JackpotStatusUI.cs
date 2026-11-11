using TMPro;
using UnityEngine;

public class JackpotStatusUI : MonoBehaviour
{
    private const string CRITICAL_TEXT_PREFIX = "CRITICAL HIT ";
    private const string DEBUFF_TEXT_PREFIX = "ENEMIES DEBUFFED ";

    [SerializeField] private TextMeshProUGUI criticalText;
    [SerializeField] private TextMeshProUGUI debuffText;

    private void Update()
    {
        //each line is only visible while its reward is running, with the seconds that are left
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
    }
}
