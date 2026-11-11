using System.Collections.Generic;
using UnityEngine;

namespace LuckyDice
{
    public enum GameState { Ready, Playing, Shop, Jackpot, Over }

    /// <summary>
    /// Owns the whole run. It boots itself after the first scene loads, so you never have to
    /// add it to a scene: open any scene, press Play.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (Instance != null) return;
            new GameObject("LuckyDiceGame").AddComponent<GameManager>();
        }

        // ---- exposed to the HUD ----------------------------------------------
        public GameState State { get; private set; }
        public PlayerController Player { get { return player; } }
        public DiceSystem Dice { get { return dice; } }
        public float Elapsed { get { return elapsed; } }
        public int Souls { get { return souls; } }
        public int Kills { get { return kills; } }
        public float CritTimer { get { return critTimer; } }
        public float DebuffTimer { get { return debuffTimer; } }
        public float RollCooldownRemaining { get { return Mathf.Max(0f, rollCooldown); } }
        public float RollCooldownTotal { get { return CurrentCooldown(); } }
        public int Score { get { return killScore + jackpots * 100 + Mathf.FloorToInt(elapsed) * 2 + (won ? 500 : 0); } }

        // ---- state ---------------------------------------------------------------
        Camera cam;
        Transform world;
        PlayerController player;
        HudUI hud;
        DiceSystem dice;
        SpriteRenderer floor;
        readonly List<Enemy> enemies = new List<Enemy>();
        readonly List<Projectile> shots = new List<Projectile>();

        float elapsed, spawnTimer, rollCooldown, critTimer, debuffTimer, stateTimer, shake;
        int killScore, kills, souls, jackpots;
        int dmgLevel, cdLevel, loadedLevel, vitLevel;
        bool won;
        Vector2 camCenter;

        const int MaxCooldownLevel = 8;
        const int MaxLoadedLevel = 6;
        const int MaxVitalityLevel = 5;
        const string HighScoreKey = "LuckyDice_HighScore";

        static readonly Color NightBg = new Color(0.03f, 0.03f, 0.1f);
        static readonly Color DawnBg = new Color(0.95f, 0.5f, 0.32f);
        static readonly Color NightFloor = new Color(0.07f, 0.07f, 0.16f);
        static readonly Color DawnFloor = new Color(0.36f, 0.22f, 0.28f);
        static readonly Color[] RollColors =
        {
            new Color(0.75f, 0.8f, 0.9f),   // 1
            new Color(0.5f, 0.85f, 1f),     // 2
            new Color(0.5f, 1f, 0.6f),      // 3
            new Color(1f, 0.95f, 0.45f),    // 4
            new Color(1f, 0.65f, 0.3f),     // 5
            new Color(1f, 0.4f, 0.4f)       // 6
        };

        // =========================================================== lifecycle

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            SetupCamera();
            Sfx.Init(gameObject);
            NewRun();
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void SetupCamera()
        {
            cam = Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera");
                go.tag = "MainCamera";
                cam = go.AddComponent<Camera>();
            }
            if (cam.GetComponent<AudioListener>() == null && FindFirstObjectByType<AudioListener>() == null)
                cam.gameObject.AddComponent<AudioListener>();

            cam.orthographic = true;
            cam.orthographicSize = 6.5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = NightBg;
            cam.transform.rotation = Quaternion.identity;
        }

        void NewRun()
        {
            if (world != null) Destroy(world.gameObject);
            world = new GameObject("World").transform;
            world.SetParent(transform, false);

            enemies.Clear();
            shots.Clear();
            elapsed = spawnTimer = rollCooldown = critTimer = debuffTimer = stateTimer = shake = 0f;
            killScore = kills = souls = jackpots = 0;
            dmgLevel = cdLevel = loadedLevel = vitLevel = 0;
            won = false;

            dice = new DiceSystem();
            BuildArena();
            player = PlayerController.Create(world);
            hud = HudUI.Create(world, cam);

            camCenter = Vector2.zero;
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.backgroundColor = NightBg;

            State = GameState.Ready;
            hud.ShowPanel("LUCKY DICE",
                "Survive until dawn. Every attack is a roll of the dice.\n\n" +
                "WASD / arrows  move        Mouse  aim\n" +
                "Click or hold SPACE  =  roll the dice and attack\n\n" +
                "Damage  =  (10 + upgrades)  x  dice number\n" +
                "Three identical rolls in a row  =  JACKPOT!\n" +
                "B  =  shop (spend souls)\n\n" +
                "Press SPACE or click to begin");
        }

        void BuildArena()
        {
            float a = GameConfig.ArenaHalfSize;
            floor = SpriteFactory.Make("Floor", SpriteFactory.Square, NightFloor, new Vector2(a * 2f, a * 2f), 0, world);

            // golden border
            Color border = new Color(0.9f, 0.72f, 0.28f);
            float th = 0.5f;
            SpriteFactory.Make("BorderN", SpriteFactory.Square, border, new Vector2(a * 2f + th * 2f, th), 1, world).transform.position = new Vector3(0f, a + th * 0.5f, 0f);
            SpriteFactory.Make("BorderS", SpriteFactory.Square, border, new Vector2(a * 2f + th * 2f, th), 1, world).transform.position = new Vector3(0f, -a - th * 0.5f, 0f);
            SpriteFactory.Make("BorderE", SpriteFactory.Square, border, new Vector2(th, a * 2f), 1, world).transform.position = new Vector3(a + th * 0.5f, 0f, 0f);
            SpriteFactory.Make("BorderW", SpriteFactory.Square, border, new Vector2(th, a * 2f), 1, world).transform.position = new Vector3(-a - th * 0.5f, 0f, 0f);

            // pachinko pins
            for (int i = 0; i < 150; i++)
            {
                float s = Random.Range(0.12f, 0.24f);
                var pin = SpriteFactory.Make("Pin", SpriteFactory.Circle, new Color(1f, 0.95f, 0.8f, 0.14f), new Vector2(s, s), 1, world);
                pin.transform.position = new Vector3(Random.Range(-a, a), Random.Range(-a, a), 0f);
            }
        }

        // =========================================================== update

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            stateTimer += dt;

            switch (State)
            {
                case GameState.Ready:
                    if (GameInput.StartPressed())
                    {
                        State = GameState.Playing;
                        hud.HidePanel();
                    }
                    break;
                case GameState.Playing: TickPlaying(dt); break;
                case GameState.Shop: TickShop(); break;
                case GameState.Jackpot: TickJackpot(); break;
                case GameState.Over:
                    if (stateTimer > 0.5f && GameInput.RestartPressed()) NewRun();
                    break;
            }

            hud.Refresh(this);
        }

        void LateUpdate()
        {
            if (player == null) return;

            float a = GameConfig.ArenaHalfSize;
            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;
            float lx = Mathf.Max(0f, a - halfW);
            float ly = Mathf.Max(0f, a - halfH);

            Vector2 target = player.transform.position;
            target.x = Mathf.Clamp(target.x, -lx, lx);
            target.y = Mathf.Clamp(target.y, -ly, ly);
            camCenter = Vector2.Lerp(camCenter, target, 1f - Mathf.Exp(-8f * Time.deltaTime));

            shake = Mathf.MoveTowards(shake, 0f, Time.deltaTime * 1.5f);
            Vector2 off = Random.insideUnitCircle * shake * 0.4f;
            cam.transform.position = new Vector3(camCenter.x + off.x, camCenter.y + off.y, -10f);
        }

        void TickPlaying(float dt)
        {
            elapsed += dt;
            if (elapsed >= GameConfig.SurviveSeconds) { End(true); return; }
            float progress = Mathf.Clamp01(elapsed / GameConfig.SurviveSeconds);

            // night -> dawn
            cam.backgroundColor = Color.Lerp(NightBg, DawnBg, progress);
            floor.color = Color.Lerp(NightFloor, DawnFloor, progress);

            critTimer = Mathf.Max(0f, critTimer - dt);
            debuffTimer = Mathf.Max(0f, debuffTimer - dt);
            rollCooldown -= dt;

            player.Tick(dt, cam);

            if (GameInput.FireHeld() && rollCooldown <= 0f)
            {
                Fire();
                if (State != GameState.Playing) return; // jackpot paused the game
            }

            if (GameInput.ShopPressed())
            {
                OpenShop();
                return;
            }

            Spawn(dt, progress);

            // ---- enemies
            bool debuffed = debuffTimer > 0f;
            float speedMul = debuffed ? GameConfig.DebuffSpeedMultiplier : 1f;
            Vector2 pp = player.transform.position;
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                var e = enemies[i];
                e.Tick(dt, pp, speedMul, debuffed);

                if (!debuffed && e.CanAttack)
                {
                    float reach = e.Radius + PlayerController.Radius;
                    if (((Vector2)e.transform.position - pp).sqrMagnitude < reach * reach)
                    {
                        e.AttackTimer = 1f;
                        player.TakeDamage(e.ContactDamage);
                        Sfx.Hurt();
                        shake = Mathf.Max(shake, 0.35f);
                        if (player.Health <= 0f) { End(false); return; }
                    }
                }
            }

            // ---- projectiles
            for (int j = shots.Count - 1; j >= 0; j--)
            {
                var s = shots[j];
                s.Tick(dt);
                bool remove = s.Life <= 0f;

                if (!remove)
                {
                    Vector2 sp = s.transform.position;
                    for (int i = enemies.Count - 1; i >= 0; i--)
                    {
                        var e = enemies[i];
                        if (s.AlreadyHit.Contains(e)) continue;
                        float reach = s.Radius + e.Radius;
                        if (((Vector2)e.transform.position - sp).sqrMagnitude > reach * reach) continue;

                        s.AlreadyHit.Add(e);
                        bool dead = e.TakeDamage(s.Damage);
                        Sfx.Hit();
                        hud.FloatText(e.transform.position + Vector3.up * 0.5f, Mathf.RoundToInt(s.Damage).ToString(), Color.white, 30);
                        if (dead) Kill(e, i);

                        s.Pierce--;
                        if (s.Pierce <= 0) { remove = true; break; }
                    }
                }

                if (remove)
                {
                    Destroy(s.gameObject);
                    shots.RemoveAt(j);
                }
            }
        }

        void Kill(Enemy e, int index)
        {
            enemies.RemoveAt(index);
            kills++;
            souls += e.Souls;
            killScore += e.ScoreValue;
            Destroy(e.gameObject);
        }

        // =========================================================== dice attack

        float CurrentCooldown()
        {
            float cd = GameConfig.BaseRollCooldown * Mathf.Pow(1f - GameConfig.CooldownReductionPerLevel, cdLevel);
            return Mathf.Max(GameConfig.MinRollCooldown, cd);
        }

        float BaseDamageNow()
        {
            return GameConfig.BaseDamage + GameConfig.DamagePerUpgrade * dmgLevel;
        }

        void Fire()
        {
            bool jackpot;
            int roll = dice.Roll(out jackpot);
            bool crit = critTimer > 0f;

            // damage = (base + upgrades) x dice number  (x crit multiplier while a Critical Hit is active)
            float dmg = BaseDamageNow() * roll * (crit ? GameConfig.CritMultiplier : 1f);

            Vector2 origin = (Vector2)player.transform.position + player.Aim * 0.7f;
            shots.Add(Projectile.Create(world, origin, player.Aim, dmg, roll, crit));
            rollCooldown = CurrentCooldown();

            Sfx.Roll(roll);
            bool lucky = roll == dice.LuckyNumber;
            hud.FloatText(player.transform.position + Vector3.up * 1.0f, roll.ToString(), lucky ? new Color(1f, 0.85f, 0.25f) : RollColors[Mathf.Clamp(roll - 1, 0, 5)], lucky ? 68 : 52);

            if (jackpot) EnterJackpot(roll);
        }

        // =========================================================== jackpot

        void EnterJackpot(int number)
        {
            State = GameState.Jackpot;
            stateTimer = 0f;
            jackpots++;
            shake = 0.6f;
            Sfx.Jackpot();
            hud.ShowPanel("JACKPOT!",
                "[ " + number + " ]   [ " + number + " ]   [ " + number + " ]\n\n" +
                "Choose your reward\n\n" +
                "1  -  FULL REGENERATION   (health + armor restored)\n" +
                "2  -  CRITICAL HIT   (x" + GameConfig.CritMultiplier.ToString("0") + " damage for " + GameConfig.CritDuration.ToString("0") + "s)\n" +
                "3  -  DEBUFF ENEMIES   (slowed, and their attacks are neglected for " + GameConfig.DebuffDuration.ToString("0") + "s)");
        }

        void TickJackpot()
        {
            if (stateTimer < 0.35f) return; // ignore accidental presses

            int choice = 0;
            for (int n = 1; n <= 3; n++)
                if (GameInput.NumberPressed(n)) choice = n;
            if (choice == 0) return;

            switch (choice)
            {
                case 1:
                    player.FullRegeneration();
                    hud.Toast("FULL REGENERATION!", 1.5f);
                    break;
                case 2:
                    critTimer = GameConfig.CritDuration;
                    hud.Toast("CRITICAL HIT!", 1.5f);
                    break;
                case 3:
                    debuffTimer = GameConfig.DebuffDuration;
                    hud.Toast("ENEMIES DEBUFFED!", 1.5f);
                    break;
            }

            Sfx.Buy();
            dice.ClearHistory();
            hud.HidePanel();
            State = GameState.Playing;
            rollCooldown = Mathf.Max(rollCooldown, 0.2f);
        }

        // =========================================================== shop

        void OpenShop()
        {
            State = GameState.Shop;
            stateTimer = 0f;
            hud.ShowPanel("SHOP", ShopText());
        }

        int CostDamage() { return 15 + 10 * dmgLevel; }
        int CostCooldown() { return 20 + 15 * cdLevel; }
        int CostLoaded() { return 25 + 20 * loadedLevel; }
        int CostVitality() { return 15 + 12 * vitLevel; }

        string ShopText()
        {
            string s = "Souls:  " + souls + "\n\n";
            s += "1  -  BASE DAMAGE +" + GameConfig.DamagePerUpgrade.ToString("0") + "     Lv " + dmgLevel + "     cost " + CostDamage() + "\n";
            s += "        damage = (" + GameConfig.BaseDamage.ToString("0") + " + " + GameConfig.DamagePerUpgrade.ToString("0") + " x " + dmgLevel + ")  x  dice number\n\n";

            s += "2  -  ROLL COOLDOWN -" + Mathf.RoundToInt(GameConfig.CooldownReductionPerLevel * 100f) + "%     Lv " + cdLevel + "/" + MaxCooldownLevel + "     " + (cdLevel >= MaxCooldownLevel ? "MAX" : "cost " + CostCooldown()) + "\n";
            s += "        now " + CurrentCooldown().ToString("0.00") + "s between rolls\n\n";

            s += "3  -  LOADED DICE     Lv " + loadedLevel + "/" + MaxLoadedLevel + "     " + (loadedLevel >= MaxLoadedLevel ? "MAX" : "cost " + CostLoaded()) + "\n";
            s += "        your lucky number " + dice.LuckyNumber + " comes up more often\n\n";

            s += "4  -  VITALITY +25 HP, +10 armor     Lv " + vitLevel + "/" + MaxVitalityLevel + "     " + (vitLevel >= MaxVitalityLevel ? "MAX" : "cost " + CostVitality()) + "\n\n\n";
            s += "Press 1-4 to buy.   B / Tab / Esc to close.";
            return s;
        }

        void TickShop()
        {
            if (GameInput.ShopPressed())
            {
                hud.HidePanel();
                State = GameState.Playing;
                return;
            }
            for (int n = 1; n <= 4; n++)
            {
                if (GameInput.NumberPressed(n))
                {
                    if (TryBuy(n)) Sfx.Buy(); else Sfx.Deny();
                    hud.SetPanelBody(ShopText());
                }
            }
        }

        bool TryBuy(int item)
        {
            switch (item)
            {
                case 1:
                    if (souls < CostDamage()) return false;
                    souls -= CostDamage();
                    dmgLevel++;
                    return true;
                case 2:
                    if (cdLevel >= MaxCooldownLevel || souls < CostCooldown()) return false;
                    souls -= CostCooldown();
                    cdLevel++;
                    return true;
                case 3:
                    if (loadedLevel >= MaxLoadedLevel || souls < CostLoaded()) return false;
                    souls -= CostLoaded();
                    loadedLevel++;
                    dice.LoadedLevel = loadedLevel;
                    return true;
                case 4:
                    if (vitLevel >= MaxVitalityLevel || souls < CostVitality()) return false;
                    souls -= CostVitality();
                    vitLevel++;
                    player.MaxHealth += 25f;
                    player.Health = Mathf.Min(player.MaxHealth, player.Health + 25f);
                    player.MaxArmor += 10f;
                    player.Armor = Mathf.Min(player.MaxArmor, player.Armor + 10f);
                    return true;
            }
            return false;
        }

        // =========================================================== spawning

        void Spawn(float dt, float progress)
        {
            spawnTimer -= dt;
            if (spawnTimer > 0f || enemies.Count >= GameConfig.MaxEnemies) return;
            spawnTimer = Mathf.Lerp(GameConfig.SpawnIntervalStart, GameConfig.SpawnIntervalEnd, progress);

            int count = progress > 0.75f ? 3 : (progress > 0.4f ? 2 : 1);
            for (int i = 0; i < count; i++) SpawnOne(progress);
        }

        void SpawnOne(float progress)
        {
            float bruteChance = progress > 0.3f ? 0.06f + 0.06f * progress : 0f;
            float runnerChance = 0.15f + 0.25f * progress;
            float r = Random.value;
            EnemyKind kind = r < bruteChance ? EnemyKind.Brute
                           : (r < bruteChance + runnerChance ? EnemyKind.Runner : EnemyKind.Grunt);

            Vector2 dir = Random.insideUnitCircle;
            if (dir.sqrMagnitude < 0.01f) dir = Vector2.right;
            dir.Normalize();

            float dist = cam.orthographicSize * cam.aspect + 2f;
            Vector2 pos = (Vector2)player.transform.position + dir * dist;
            float lim = GameConfig.ArenaHalfSize - 0.5f;
            pos.x = Mathf.Clamp(pos.x, -lim, lim);
            pos.y = Mathf.Clamp(pos.y, -lim, lim);

            enemies.Add(Enemy.Create(world, kind, pos, progress));
        }

        // =========================================================== end of run

        void End(bool survived)
        {
            won = survived;
            State = GameState.Over;
            stateTimer = 0f;
            if (survived) Sfx.Win(); else Sfx.Lose();

            int final = Score;
            int best = PlayerPrefs.GetInt(HighScoreKey, 0);
            bool newBest = final > best;
            if (newBest)
            {
                PlayerPrefs.SetInt(HighScoreKey, final);
                PlayerPrefs.Save();
                best = final;
            }

            string title = survived ? "DAWN BREAKS!" : "THE NIGHT CLAIMS YOU";
            int m = (int)(elapsed / 60f);
            int s = (int)(elapsed % 60f);
            hud.ShowPanel(title,
                "Survived  " + m.ToString("00") + ":" + s.ToString("00") + "      Kills  " + kills + "      Jackpots  " + jackpots + "\n\n" +
                "SCORE  " + final + (newBest ? "     NEW HIGH SCORE!" : "") + "\n" +
                "BEST  " + best + "\n\n\n" +
                "Press R to roll again");
        }
    }
}
