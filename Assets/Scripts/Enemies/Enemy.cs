using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public static event EventHandler<OnAnyEnemyKilledEventArgs> OnAnyEnemyKilled;
    public class OnAnyEnemyKilledEventArgs : EventArgs
    {
        public int scoreValue;
        public int moneyValue;
    }

    public static void ResetStaticData()
    {
        OnAnyEnemyKilled = null;
    }

    public event EventHandler OnDamaged;
    public event EventHandler OnAttacked;

    [SerializeField] private EnemySO enemySO;
    [SerializeField] private Rigidbody2D enemyRigidbody2D;

    private int health;
    private float moveSpeed;
    private int damage;
    private float attackTimer;
    private bool isWalking;

    private void Awake()
    {
        //difficulty starts at 0 and keeps growing with the time survived, so enemies that spawn later are stronger
        float difficulty = LuckyDiceGameManager.Instance.GetDifficulty();

        health = Mathf.RoundToInt(enemySO.healthMAX * (1f + difficulty * enemySO.healthGrowth));
        moveSpeed = enemySO.moveSpeed * (1f + difficulty * enemySO.moveSpeedGrowth);
        damage = Mathf.RoundToInt(enemySO.damage * (1f + difficulty * enemySO.damageGrowth));
    }

    private void Update()
    {
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        if (!LuckyDiceGameManager.Instance.IsGamePlaying())
        {
            enemyRigidbody2D.linearVelocity = Vector2.zero;
            isWalking = false;
            return;
        }

        //chase: always move straight toward the player. Other enemies are solid, so they push each other apart
        Vector2 moveDirection = (Player.Instance.transform.position - transform.position).normalized;

        float currentMoveSpeed = moveSpeed;
        if (JackpotManager.Instance.IsDebuffActive())
        {
            currentMoveSpeed *= JackpotManager.Instance.GetDebuffMoveSpeedMultiplier();
        }

        enemyRigidbody2D.linearVelocity = moveDirection * currentMoveSpeed;
        isWalking = true;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        //called by Unity every physics step while this enemy keeps touching another collider
        if (JackpotManager.Instance.IsDebuffActive()) return; //debuffed enemies cannot attack
        if (attackTimer > 0f) return;

        if (collision.gameObject.TryGetComponent(out Player player))
        {
            player.TakeDamage(damage);
            attackTimer = enemySO.attackTimerMAX; //so touching the player hurts once per attack, not every physics step

            OnAttacked?.Invoke(this, EventArgs.Empty);
        }
    }

    public bool IsWalking()
    {
        return isWalking;
    }

    public void TakeDamage(int damage)
    {
        if (health <= 0) return; //already dying, two shots can land in the same frame

        health -= damage;

        OnDamaged?.Invoke(this, EventArgs.Empty);

        if (health <= 0)
        {
            OnAnyEnemyKilled?.Invoke(this, new OnAnyEnemyKilledEventArgs
            {
                scoreValue = enemySO.scoreValue,
                moneyValue = enemySO.moneyValue
            });

            Destroy(gameObject);
        }
    }
}
