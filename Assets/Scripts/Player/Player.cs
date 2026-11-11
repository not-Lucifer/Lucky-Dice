using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }

    public event EventHandler<OnAttackFiredEventArgs> OnAttackFired;
    public class OnAttackFiredEventArgs : EventArgs
    {
        public int damage;
        public bool isLuckyFireRateBonusActive;
    }
    public event EventHandler<OnHealthChangedEventArgs> OnHealthChanged;
    public class OnHealthChangedEventArgs : EventArgs
    {
        public float healthNormalized;
        public float armorNormalized;
    }
    public event EventHandler OnDied;

    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private int healthMAX = 100;
    [SerializeField] private int armorMAX = 50;
    [SerializeField] private int baseDamage = 10;
    [SerializeField] private int damagePerUpgrade = 2;
    [SerializeField] private int baseDamageUpgrades; //bought in the shop in M5, change it here to test the formula
    [SerializeField] private float attackCooldownTimerMAX = 0.25f;
    [SerializeField] private int luckyNumberDamageMultiplier = 2;
    [SerializeField] private int luckyNumberDamageLimit = 60;
    [SerializeField] private float luckyNumberFireRateMultiplier = 1.5f;
    [SerializeField] private float shootPointOffset = 0.7f;
    [SerializeField] private Rigidbody2D playerRigidbody2D;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private DiceProjectile diceProjectilePrefab;

    private Vector2 aimDirection = Vector2.up;
    private float attackCooldownTimer;
    private bool isWalking;
    private int health;
    private int armor;

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than one Player instance");
        }
        Instance = this;

        health = healthMAX;
        armor = armorMAX;
    }

    private void Update()
    {
        if (!LuckyDiceGameManager.Instance.IsGamePlaying()) return;

        HandleAim();
        HandleAttack();
    }

    private void FixedUpdate()
    {
        //FixedUpdate runs on the physics clock, so Rigidbody2D changes belong here and not in Update
        HandleMovement();
    }

    private void HandleMovement()
    {
        if (!LuckyDiceGameManager.Instance.IsGamePlaying())
        {
            playerRigidbody2D.linearVelocity = Vector2.zero; //otherwise the body keeps sliding with its last velocity
            isWalking = false;
            return;
        }

        Vector2 inputVector = GameInput.Instance.GetMovementVectorNormalized();

        //velocity is already "units per second", so no Time.deltaTime. The physics engine stops the body at walls
        playerRigidbody2D.linearVelocity = inputVector * moveSpeed;

        isWalking = inputVector != Vector2.zero;
    }

    private void HandleAim()
    {
        //the mouse is in screen pixels, the player is in world units, so convert before comparing
        Vector2 aimWorldPosition = mainCamera.ScreenToWorldPoint(GameInput.Instance.GetAimScreenPosition());
        Vector2 direction = aimWorldPosition - (Vector2)transform.position;

        if (direction != Vector2.zero)
        {
            aimDirection = direction.normalized;
        }
    }

    private void HandleAttack()
    {
        if (attackCooldownTimer > 0f)
        {
            attackCooldownTimer -= Time.deltaTime;
        }

        if (!GameInput.Instance.IsAttackPressed()) return;
        if (!DiceManager.Instance.HasDiceNumber()) return; //nothing to multiply the damage with until the first roll
        if (attackCooldownTimer > 0f) return;

        int damage = GetAttackDamage();

        attackCooldownTimer = attackCooldownTimerMAX;
        if (IsLuckyFireRateBonusActive())
        {
            //1.5x rate of fire means the wait between two shots is 1.5x shorter
            attackCooldownTimer = attackCooldownTimerMAX / luckyNumberFireRateMultiplier;
        }

        Vector3 shootPosition = transform.position + (Vector3)(aimDirection * shootPointOffset);
        DiceProjectile diceProjectile = Instantiate(diceProjectilePrefab, shootPosition, Quaternion.identity);
        diceProjectile.Setup(aimDirection, damage);

        OnAttackFired?.Invoke(this, new OnAttackFiredEventArgs
        {
            damage = damage,
            isLuckyFireRateBonusActive = IsLuckyFireRateBonusActive()
        });
    }

    private int GetAttackDamage()
    {
        int damage = GetDiceDamage();

        if (IsLuckyDamageBonusActive())
        {
            damage *= luckyNumberDamageMultiplier;
        }
        if (JackpotManager.Instance.IsCriticalActive())
        {
            //the jackpot critical replaces the dice damage: every shot deals this fixed amount while it lasts
            damage = JackpotManager.Instance.GetCriticalDamage();
        }

        return damage;
    }

    private int GetDiceDamage()
    {
        return (baseDamage + damagePerUpgrade * baseDamageUpgrades) * DiceManager.Instance.GetDiceNumber();
    }

    private bool IsLuckyDamageBonusActive()
    {
        //Lucky Number bonus 1: double damage, but only while the doubled damage stays within the limit
        return DiceManager.Instance.IsDiceNumberLucky() && GetDiceDamage() * luckyNumberDamageMultiplier <= luckyNumberDamageLimit;
    }

    private bool IsLuckyFireRateBonusActive()
    {
        //Lucky Number bonus 2: when doubling would go past the limit, the player shoots faster instead
        return DiceManager.Instance.IsDiceNumberLucky() && !IsLuckyDamageBonusActive();
    }

    public void TakeDamage(int damage)
    {
        if (health <= 0) return; //already dead

        //armor soaks up the damage first, whatever is left over goes to health
        int armorDamage = Mathf.Min(armor, damage);
        armor -= armorDamage;
        health = Mathf.Max(health - (damage - armorDamage), 0);

        OnHealthChanged?.Invoke(this, new OnHealthChangedEventArgs
        {
            healthNormalized = (float)health / healthMAX, //cast to float, int / int would throw away the decimals
            armorNormalized = (float)armor / armorMAX
        });

        if (health == 0)
        {
            OnDied?.Invoke(this, EventArgs.Empty);
        }
    }

    public void HealFull()
    {
        health = healthMAX;
        armor = armorMAX;

        OnHealthChanged?.Invoke(this, new OnHealthChangedEventArgs
        {
            healthNormalized = 1f,
            armorNormalized = 1f
        });
    }

    public void AddBaseDamageUpgrade()
    {
        baseDamageUpgrades++;
    }

    public void IncreaseHealthMax(int amount)
    {
        //the new health points are filled straight away, otherwise the upgrade would look like damage on the bar
        healthMAX += amount;
        health += amount;
        RaiseHealthChanged();
    }

    public void IncreaseArmorMax(int amount)
    {
        armorMAX += amount;
        armor += amount;
        RaiseHealthChanged();
    }

    public void HealHealth()
    {
        health = healthMAX;
        RaiseHealthChanged();
    }

    public void RepairArmor()
    {
        armor = armorMAX;
        RaiseHealthChanged();
    }

    public bool IsHealthFull()
    {
        return health >= healthMAX;
    }

    public bool IsArmorFull()
    {
        return armor >= armorMAX;
    }

    private void RaiseHealthChanged()
    {
        OnHealthChanged?.Invoke(this, new OnHealthChangedEventArgs
        {
            healthNormalized = (float)health / healthMAX,
            armorNormalized = (float)armor / armorMAX
        });
    }

    public bool IsWalking()
    {
        return isWalking;
    }

    public Vector2 GetAimDirectionNormalized()
    {
        return aimDirection;
    }
}
