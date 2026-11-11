using System.Collections.Generic;
using UnityEngine;

namespace LuckyDice
{
    /// <summary>
    /// The heart of the design: every attack rolls a die. Three identical rolls in a row = JACKPOT.
    /// One face is the run's LUCKY NUMBER; the Loaded Dice shop upgrade makes it come up more often.
    /// </summary>
    public class DiceSystem
    {
        /// <summary>Last (up to) 3 rolls, oldest first. Shown as the pachinko reels in the HUD.</summary>
        public readonly List<int> History = new List<int>();

        public int LuckyNumber { get; private set; }
        public int LoadedLevel;

        public DiceSystem()
        {
            LuckyNumber = Random.Range(1, GameConfig.DiceSides + 1);
        }

        /// <summary>Roll the die. <paramref name="jackpot"/> is true when the last 3 rolls match.</summary>
        public int Roll(out bool jackpot)
        {
            int sides = GameConfig.DiceSides;
            float luckyWeight = 1f + LoadedLevel * GameConfig.LoadedDiceWeightPerLevel;
            float total = (sides - 1) + luckyWeight;
            float pick = Random.value * total;

            int value = sides; // fallback guards against float rounding at the top end
            for (int n = 1; n <= sides; n++)
            {
                float w = (n == LuckyNumber) ? luckyWeight : 1f;
                if (pick < w) { value = n; break; }
                pick -= w;
            }

            History.Add(value);
            while (History.Count > 3) History.RemoveAt(0);

            jackpot = History.Count == 3 && History[0] == History[1] && History[1] == History[2];
            return value;
        }

        /// <summary>Called once a jackpot reward is chosen, so a 4th matching roll can't re-trigger it.</summary>
        public void ClearHistory()
        {
            History.Clear();
        }
    }
}
