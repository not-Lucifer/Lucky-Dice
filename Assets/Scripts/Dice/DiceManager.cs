using System;
using UnityEngine;

public class DiceManager : MonoBehaviour
{
    public static DiceManager Instance { get; private set; }

    public event EventHandler<OnDiceRolledEventArgs> OnDiceRolled;
    public class OnDiceRolledEventArgs : EventArgs
    {
        public int diceNumber;
        public bool isLuckyNumber;
    }
    public event EventHandler OnJackpotTriggered;
    public event EventHandler OnLuckyNumberChanged;

    private const int DICE_SIDES = 6;
    private const int JACKPOT_STREAK = 3;

    [SerializeField] private float rollCooldownTimerMAX = 2f;
    [SerializeField] private float rollCooldownTimerFastestMAX = 0.6f;
    [SerializeField] private float rollCooldownUpgradeMultiplier = 0.91f; //each upgrade keeps 91% of the cooldown, so it is 9% shorter
    [SerializeField] private float luckyNumberTimerMAX = 60f;
    [SerializeField] private float luckyNumberWeightPerLevel = 0.8f;
    [SerializeField] private float repeatWeightPerJackpotCharge = 0.15f;
    [SerializeField] private int jackpotChargeMAX = 40;
    [SerializeField] private int loadedDiceLevel; //raised by the Loaded Dice shop item, change it here to test

    private int luckyNumber;
    private int diceNumber; //the number currently on the die, 0 until the first roll
    private int lastDiceNumber;
    private int sameNumberStreak;
    private float rollCooldownTimer;
    private float luckyNumberTimer;
    private int jackpotCharge; //kills since the last jackpot, it makes the die more likely to repeat its number

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than one DiceManager instance");
        }
        Instance = this;

        //picked in Awake so the UI can already read it in Start
        luckyNumber = UnityEngine.Random.Range(1, DICE_SIDES + 1); //UnityEngine.Random because "using System" also has a Random. The int max is exclusive, so +1
        luckyNumberTimer = luckyNumberTimerMAX;
    }

    private void Start()
    {
        GameInput.Instance.OnRollAction += GameInput_OnRollAction;
        Enemy.OnAnyEnemyKilled += Enemy_OnAnyEnemyKilled;
        LuckyDiceGameManager.Instance.OnStateChanged += LuckyDiceGameManager_OnStateChanged;
    }

    private void LuckyDiceGameManager_OnStateChanged(object sender, EventArgs e)
    {
        //the first roll is free when the countdown ends, so the very first click already shoots.
        //OnStateChanged also fires when the shop or jackpot screen closes, HasDiceNumber() keeps this to the run start
        if (LuckyDiceGameManager.Instance.IsGamePlaying() && !HasDiceNumber())
        {
            RollDice();
        }
    }

    private void Update()
    {
        if (!LuckyDiceGameManager.Instance.IsGamePlaying()) return;

        if (rollCooldownTimer > 0f)
        {
            rollCooldownTimer -= Time.deltaTime;
        }

        luckyNumberTimer -= Time.deltaTime;
        if (luckyNumberTimer <= 0f)
        {
            luckyNumberTimer = luckyNumberTimerMAX;
            ChangeLuckyNumber();
        }
    }

    private void GameInput_OnRollAction(object sender, EventArgs e)
    {
        if (!LuckyDiceGameManager.Instance.IsGamePlaying()) return;
        if (!IsRollReady()) return;

        RollDice();
    }

    private void Enemy_OnAnyEnemyKilled(object sender, Enemy.OnAnyEnemyKilledEventArgs e)
    {
        if (jackpotCharge < jackpotChargeMAX)
        {
            jackpotCharge++;
        }
    }

    private void RollDice()
    {
        rollCooldownTimer = rollCooldownTimerMAX;

        diceNumber = GetWeightedDiceNumber();

        if (diceNumber == lastDiceNumber)
        {
            sameNumberStreak++;
        }
        else
        {
            lastDiceNumber = diceNumber;
            sameNumberStreak = 1;
        }

        OnDiceRolled?.Invoke(this, new OnDiceRolledEventArgs
        {
            diceNumber = diceNumber,
            isLuckyNumber = diceNumber == luckyNumber
        });

        if (sameNumberStreak >= JACKPOT_STREAK)
        {
            //reset so a 4th identical roll does not trigger a second jackpot straight away
            lastDiceNumber = 0;
            sameNumberStreak = 0;
            jackpotCharge = 0; //the charge is spent, the next jackpot has to be earned with new kills
            OnJackpotTriggered?.Invoke(this, EventArgs.Empty);
        }
    }

    private int GetWeightedDiceNumber()
    {
        //pick a point on a line that is as long as all the weights together, then walk the faces until we pass it
        float randomWeight = UnityEngine.Random.Range(0f, GetTotalWeight());

        for (int number = 1; number <= DICE_SIDES; number++)
        {
            float weight = GetDiceNumberWeight(number);

            if (randomWeight < weight)
            {
                return number;
            }
            randomWeight -= weight;
        }

        return DICE_SIDES; //only reached when randomWeight is exactly the total weight (the float max is inclusive)
    }

    private float GetDiceNumberWeight(int number)
    {
        //every face starts with weight 1. A heavier face comes up more often
        float weight = 1f;

        if (number == luckyNumber)
        {
            weight += loadedDiceLevel * luckyNumberWeightPerLevel; //Loaded Dice shop upgrade
        }
        if (number == diceNumber)
        {
            weight += jackpotCharge * repeatWeightPerJackpotCharge; //jackpot charge: kills make the die repeat its number
        }

        return weight;
    }

    private float GetTotalWeight()
    {
        float totalWeight = 0f;
        for (int number = 1; number <= DICE_SIDES; number++)
        {
            totalWeight += GetDiceNumberWeight(number);
        }
        return totalWeight;
    }

    private void ChangeLuckyNumber()
    {
        int newLuckyNumber = luckyNumber;
        while (newLuckyNumber == luckyNumber)
        {
            //keep picking until it is a different number, so the change is always visible
            newLuckyNumber = UnityEngine.Random.Range(1, DICE_SIDES + 1);
        }
        luckyNumber = newLuckyNumber;

        OnLuckyNumberChanged?.Invoke(this, EventArgs.Empty);
    }

    public void UpgradeRollCooldown()
    {
        //Max keeps the cooldown from going below the fastest value, however many upgrades are bought
        rollCooldownTimerMAX = Mathf.Max(rollCooldownTimerMAX * rollCooldownUpgradeMultiplier, rollCooldownTimerFastestMAX);
    }

    public bool IsRollCooldownFastest()
    {
        return rollCooldownTimerMAX <= rollCooldownTimerFastestMAX;
    }

    public void AddLoadedDiceLevel()
    {
        loadedDiceLevel++; //every level adds weight to the Lucky Number, see GetDiceNumberWeight
    }

    public void TriggerBoughtJackpot()
    {
        //a jackpot bought in the shop opens the same reward screen, but it does not touch the streak or the charge
        OnJackpotTriggered?.Invoke(this, EventArgs.Empty);
    }

    public bool IsRollReady()
    {
        return rollCooldownTimer <= 0f;
    }

    public bool HasDiceNumber()
    {
        return diceNumber != 0;
    }

    public int GetDiceNumber()
    {
        return diceNumber;
    }

    public bool IsDiceNumberLucky()
    {
        //checked live and not stored, because the Lucky Number can change while a number is on the die
        return diceNumber == luckyNumber;
    }

    public float GetRepeatChanceNormalized()
    {
        //chance that the next roll shows the same number again = that number's weight / all weights together
        return GetDiceNumberWeight(diceNumber) / GetTotalWeight();
    }

    public float GetJackpotChanceNormalized()
    {
        if (!HasDiceNumber())
        {
            return 0f; //nothing to repeat before the first roll
        }

        //a jackpot needs 3 identical rolls, so every roll that is still missing has to repeat: chance x chance
        int rollsNeeded = JACKPOT_STREAK - Mathf.Max(sameNumberStreak, 1);
        return Mathf.Pow(GetRepeatChanceNormalized(), rollsNeeded);
    }

    public int GetJackpotCharge()
    {
        return jackpotCharge;
    }

    public int GetLuckyNumber()
    {
        return luckyNumber;
    }

    public float GetLuckyNumberTimer()
    {
        return luckyNumberTimer;
    }

    public float GetRollCooldownTimer()
    {
        return Mathf.Max(rollCooldownTimer, 0f); //the timer can end a tiny bit below zero, the UI should never show that
    }

    public float GetRollCooldownTimerNormalized()
    {
        //1 right after a roll, 0 when the die is ready again
        return Mathf.Clamp01(rollCooldownTimer / rollCooldownTimerMAX);
    }
}
