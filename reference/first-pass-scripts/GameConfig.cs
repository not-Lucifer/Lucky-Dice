namespace LuckyDice
{
    /// <summary>
    /// Every tuning knob in one place. Change values here to rebalance the jam build.
    /// </summary>
    public static class GameConfig
    {
        // ---- Run ----------------------------------------------------------
        /// <summary>Seconds you must survive until dawn. 1200 = the 20 minutes from the design doc.</summary>
        public static float SurviveSeconds = 300f;
        public static float ArenaHalfSize = 20f;
        public static int MaxEnemies = 120;

        // ---- Player -------------------------------------------------------
        public static float PlayerSpeed = 5.5f;
        public static float PlayerMaxHealth = 100f;
        public static float PlayerMaxArmor = 50f;

        // ---- Dice attack: damage = (BaseDamage + DamagePerUpgrade * level) * diceRoll ----
        public static int DiceSides = 6;
        public static float BaseDamage = 10f;
        public static float DamagePerUpgrade = 2f;
        public static float BaseRollCooldown = 0.55f;
        public static float MinRollCooldown = 0.12f;
        /// <summary>Each cooldown upgrade multiplies the cooldown by (1 - this).</summary>
        public static float CooldownReductionPerLevel = 0.09f;
        public static float ProjectileSpeed = 15f;
        public static int ProjectilePierce = 2;

        // ---- Lucky number (shop: Loaded Dice) ----------------------------------
        /// <summary>Extra weight the lucky number gets per Loaded Dice level (other faces weigh 1).</summary>
        public static float LoadedDiceWeightPerLevel = 0.8f;

        // ---- Jackpot rewards ----------------------------------------------
        public static float CritMultiplier = 3f;
        public static float CritDuration = 8f;
        public static float DebuffDuration = 6f;
        /// <summary>Enemy speed multiplier while debuffed. Their attacks are also neglected.</summary>
        public static float DebuffSpeedMultiplier = 0.35f;

        // ---- Enemies -------------------------------------------------------
        public static float SpawnIntervalStart = 1.4f;
        public static float SpawnIntervalEnd = 0.35f;
        public static float EnemyHealthGrowth = 2.2f;
        public static float EnemySpeedGrowth = 0.35f;
        public static float EnemyDamageGrowth = 0.8f;
    }
}
