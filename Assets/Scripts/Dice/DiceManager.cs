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
    [SerializeField] private float luckyNumberTimerMAX = 60f;
    [SerializeField] private int luckyNumberDamageMultiplier = 2;
    [SerializeField] private float luckyNumberWeightPerLevel = 0.8f;
    [SerializeField] private int loadedDiceLevel; //the Loaded Dice shop upgrade raises this in M5, change it here to test

    private int luckyNumber;
    private int diceNumber; //the number currently on the die, 0 until the first roll
    private int lastDiceNumber;
    private int sameNumberStreak;
    private float rollCooldownTimer;
    private float luckyNumberTimer;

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
            OnJackpotTriggered?.Invoke(this, EventArgs.Empty);
        }
    }

    private int GetWeightedDiceNumber()
    {
        //every face has weight 1, only the Lucky Number is heavier, so it comes up more often
        float luckyNumberWeight = 1f + loadedDiceLevel * luckyNumberWeightPerLevel;
        float totalWeight = (DICE_SIDES - 1) + luckyNumberWeight;

        //pick a point on a line that is totalWeight long, then walk the faces until we pass it
        float randomWeight = UnityEngine.Random.Range(0f, totalWeight);

        for (int number = 1; number <= DICE_SIDES; number++)
        {
            float weight = 1f;
            if (number == luckyNumber)
            {
                weight = luckyNumberWeight;
            }

            if (randomWeight < weight)
            {
                return number;
            }
            randomWeight -= weight;
        }

        return DICE_SIDES; //only reached when randomWeight is exactly totalWeight (the float max is inclusive)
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

    public bool IsRollReady()
    {
        return rollCooldownTimer <= 0f;
    }

    public bool HasDiceNumber()
    {
        return diceNumber != 0;
    }

    public int GetDamageMultiplier()
    {
        //the number on the die multiplies the damage, and the Lucky Number multiplies it once more
        if (diceNumber == luckyNumber)
        {
            return diceNumber * luckyNumberDamageMultiplier;
        }
        return diceNumber;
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
