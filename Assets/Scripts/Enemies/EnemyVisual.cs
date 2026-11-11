using System;
using UnityEngine;

public class EnemyVisual : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color damagedColor = Color.white;
    [SerializeField] private float damagedFlashTimerMAX = 0.1f;

    private Color normalColor;
    private float damagedFlashTimer;

    private void Awake()
    {
        normalColor = spriteRenderer.color;
    }

    private void Start()
    {
        enemy.OnDamaged += Enemy_OnDamaged;
    }

    private void Update()
    {
        if (damagedFlashTimer > 0f)
        {
            damagedFlashTimer -= Time.deltaTime;
            if (damagedFlashTimer <= 0f)
            {
                spriteRenderer.color = normalColor;
            }
        }
    }

    private void Enemy_OnDamaged(object sender, EventArgs e)
    {
        //flash white for a moment so a hit that does not kill is still visible
        spriteRenderer.color = damagedColor;
        damagedFlashTimer = damagedFlashTimerMAX;
    }
}
