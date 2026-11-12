using System;
using UnityEngine;

public class EnemyVisual : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private SpriteRenderer[] spriteRendererArray; //a character is made of many sprites (head, body, legs), so all of them get tinted
    [SerializeField] private bool isArtFacingLeft; //tick this when the art was drawn looking left
    [SerializeField] private Color damagedColor = new Color(1f, 0.4f, 0.4f);
    [SerializeField] private Color debuffedColor = new Color(0.45f, 0.5f, 0.6f);
    [SerializeField] private float damagedFlashTimerMAX = 0.1f;

    private Color[] normalColorArray;
    private float damagedFlashTimer;

    private void Awake()
    {
        normalColorArray = new Color[spriteRendererArray.Length];
        for (int i = 0; i < spriteRendererArray.Length; i++)
        {
            normalColorArray[i] = spriteRendererArray[i].color;
        }
    }

    private void Start()
    {
        enemy.OnDamaged += Enemy_OnDamaged;
    }

    private void Update()
    {
        HandleFacing();
        HandleColor();
    }

    private void HandleFacing()
    {
        bool isPlayerOnLeft = Player.Instance.transform.position.x < enemy.transform.position.x;

        //a scale of -1 on X mirrors the art, so one set of sprites can look both ways
        if (isPlayerOnLeft == isArtFacingLeft)
        {
            transform.localScale = Vector3.one;
        }
        else
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }
    }

    private void HandleColor()
    {
        if (damagedFlashTimer > 0f)
        {
            damagedFlashTimer -= Time.deltaTime;
            return; //keep the red flash on screen until its timer runs out
        }

        //grey while the jackpot debuff is on, so the player can see the enemies are harmless
        if (JackpotManager.Instance.IsDebuffActive())
        {
            SetColor(debuffedColor);
        }
        else
        {
            for (int i = 0; i < spriteRendererArray.Length; i++)
            {
                spriteRendererArray[i].color = normalColorArray[i];
            }
        }
    }

    private void SetColor(Color color)
    {
        foreach (SpriteRenderer spriteRenderer in spriteRendererArray)
        {
            spriteRenderer.color = color;
        }
    }

    private void Enemy_OnDamaged(object sender, EventArgs e)
    {
        //a sprite's color multiplies the art, so white changes nothing. Red tints it, which shows a hit that does not kill
        SetColor(damagedColor);
        damagedFlashTimer = damagedFlashTimerMAX;
    }
}
