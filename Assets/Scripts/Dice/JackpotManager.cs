using System;
using UnityEngine;

public class JackpotManager : MonoBehaviour
{
    public static JackpotManager Instance { get; private set; }

    public event EventHandler<OnRewardChosenEventArgs> OnRewardChosen;
    public class OnRewardChosenEventArgs : EventArgs
    {
        public Reward reward;
    }

    public enum Reward
    {
        FullRegeneration,
        CriticalHit,
        DebuffEnemies,
    }

    [SerializeField] private float criticalTimerMAX = 8f;
    [SerializeField] private int criticalDamageMultiplier = 3;
    [SerializeField] private float debuffTimerMAX = 6f;
    [SerializeField] private float debuffMoveSpeedMultiplier = 0.35f;

    private float criticalTimer;
    private float debuffTimer;

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than one JackpotManager instance");
        }
        Instance = this;
    }

    private void Update()
    {
        //Time.deltaTime is 0 while the game is paused, so these timers wait during the jackpot screen by themselves
        if (criticalTimer > 0f)
        {
            criticalTimer -= Time.deltaTime;
        }
        if (debuffTimer > 0f)
        {
            debuffTimer -= Time.deltaTime;
        }
    }

    public void ChooseReward(Reward reward)
    {
        if (!LuckyDiceGameManager.Instance.IsJackpotActive()) return;

        switch (reward)
        {
            case Reward.FullRegeneration:
                Player.Instance.HealFull();
                break;
            case Reward.CriticalHit:
                criticalTimer = criticalTimerMAX;
                break;
            case Reward.DebuffEnemies:
                debuffTimer = debuffTimerMAX;
                break;
        }

        OnRewardChosen?.Invoke(this, new OnRewardChosenEventArgs
        {
            reward = reward
        });
    }

    public bool IsCriticalActive()
    {
        return criticalTimer > 0f;
    }

    public int GetCriticalDamageMultiplier()
    {
        return criticalDamageMultiplier;
    }

    public float GetCriticalTimer()
    {
        return criticalTimer;
    }

    public bool IsDebuffActive()
    {
        return debuffTimer > 0f;
    }

    public float GetDebuffMoveSpeedMultiplier()
    {
        return debuffMoveSpeedMultiplier;
    }

    public float GetDebuffTimer()
    {
        return debuffTimer;
    }
}
