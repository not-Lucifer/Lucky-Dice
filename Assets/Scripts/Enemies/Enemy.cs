using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public event EventHandler OnDamaged;

    [SerializeField] private EnemySO enemySO;
    [SerializeField] private Rigidbody2D enemyRigidbody2D;

    private int health;
    private float attackTimer;

    private void Awake()
    {
        health = enemySO.healthMAX;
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
            return;
        }

        //chase: always move straight toward the player. Other enemies are solid, so they push each other apart
        Vector2 moveDirection = (Player.Instance.transform.position - transform.position).normalized;

        float moveSpeed = enemySO.moveSpeed;
        if (JackpotManager.Instance.IsDebuffActive())
        {
            moveSpeed *= JackpotManager.Instance.GetDebuffMoveSpeedMultiplier();
        }

        enemyRigidbody2D.linearVelocity = moveDirection * moveSpeed;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        //called by Unity every physics step while this enemy keeps touching another collider
        if (JackpotManager.Instance.IsDebuffActive()) return; //debuffed enemies cannot attack
        if (attackTimer > 0f) return;

        if (collision.gameObject.TryGetComponent(out Player player))
        {
            player.TakeDamage(enemySO.damage);
            attackTimer = enemySO.attackTimerMAX; //so touching the player hurts once per attack, not every physics step
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        OnDamaged?.Invoke(this, EventArgs.Empty);

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
