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

    private const int DICE_SIDES = 6;
    private const int JACKPOT_STREAK = 3;

    [SerializeField] private float rollCooldownTimerMAX = 0.55f;
    [SerializeField] private float luckyNumberWeightPerLevel = 0.8f;
    [SerializeField] private int loadedDiceLevel; //the Loaded Dice shop upgrade raises this in M5, change it here to test

    private int luckyNumber;
    private int lastDiceNumber;
    private int sameNumberStreak;
    private float rollCooldownTimer;

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than one DiceManager instance");
        }
        Instance = this;

        //picked in Awake so the UI can already read it in Start
        luckyNumber = UnityEngine.Random.Range(1, DICE_SIDES + 1); //UnityEngine.Random because "using System" also has a Random. The int max is exclusive, so +1
    }

    private void Update()
    {
        if (rollCooldownTimer > 0f)
        {
            rollCooldownTimer -= Time.deltaTime;
        }
    }

    public bool IsRollReady()
    {
        return rollCooldownTimer <= 0f;
    }

    public int RollDice()
    {
        rollCooldownTimer = rollCooldownTimerMAX;

        int diceNumber = GetWeightedDiceNumber();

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

        return diceNumber;
    }

    private int GetWeightedDiceNumber()
    {
        //every face has weight 1, only the Lucky Number is heavier, so it comes up more often
        float luckyNumberWeight = 1f + loadedDiceLevel * luckyNumberWeightPerLevel;
        float totalWeight = (DICE_SIDES - 1) + luckyNumberWeight;

        //pick a point on a line that is totalWeight long, then walk the faces until we pass it
        float randomWeight = UnityEngine.Random.Range(0f, totalWeight);

        for (int diceNumber = 1; diceNumber <= DICE_SIDES; diceNumber++)
        {
            float weight = 1f;
            if (diceNumber == luckyNumber)
            {
                weight = luckyNumberWeight;
            }

            if (randomWeight < weight)
            {
                return diceNumber;
            }
            randomWeight -= weight;
        }

        return DICE_SIDES; //only reached when randomWeight is exactly totalWeight (the float max is inclusive)
    }

    public int GetLuckyNumber()
    {
        return luckyNumber;
    }
}
