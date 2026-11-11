using System;
using UnityEngine;

public class EnemyVisual : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color damagedColor = Color.white;
    [SerializeField] private Color debuffedColor = new Color(0.45f, 0.5f, 0.6f);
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
            return; //keep the white flash on screen until its timer runs out
        }

        //grey while the jackpot debuff is on, so the player can see the enemies are harmless
        if (JackpotManager.Instance.IsDebuffActive())
        {
            spriteRenderer.color = debuffedColor;
        }
        else
        {
            spriteRenderer.color = normalColor;
        }
    }

    private void Enemy_OnDamaged(object sender, EventArgs e)
    {
        //flash white for a moment so a hit that does not kill is still visible
        spriteRenderer.color = damagedColor;
        damagedFlashTimer = damagedFlashTimerMAX;
    }
}
