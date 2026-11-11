using System;
using UnityEngine;
using UnityEngine.UI;

public class JackpotUI : MonoBehaviour
{
    [SerializeField] private Button fullRegenerationButton;
    [SerializeField] private Button criticalHitButton;
    [SerializeField] private Button debuffEnemiesButton;

    private void Awake()
    {
        fullRegenerationButton.onClick.AddListener(() =>
        {
            JackpotManager.Instance.ChooseReward(JackpotManager.Reward.FullRegeneration);
        });
        criticalHitButton.onClick.AddListener(() =>
        {
            JackpotManager.Instance.ChooseReward(JackpotManager.Reward.CriticalHit);
        });
        debuffEnemiesButton.onClick.AddListener(() =>
        {
            JackpotManager.Instance.ChooseReward(JackpotManager.Reward.DebuffEnemies);
        });
    }

    private void Start()
    {
        LuckyDiceGameManager.Instance.OnStateChanged += LuckyDiceGameManager_OnStateChanged;

        Hide();
    }

    private void LuckyDiceGameManager_OnStateChanged(object sender, EventArgs e)
    {
        if (LuckyDiceGameManager.Instance.IsJackpotActive())
        {
            Show();
        }
        else
        {
            Hide();
        }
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
