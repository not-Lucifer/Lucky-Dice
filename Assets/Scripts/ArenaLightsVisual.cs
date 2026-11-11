using UnityEngine;

public class ArenaLightsVisual : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] lightSpriteRendererArray;
    [SerializeField] private Color offColor = new Color(0.35f, 0.08f, 0.3f);
    [SerializeField] private Color onColor = new Color(1f, 0.85f, 0.2f);
    [SerializeField] private float chaseSpeed = 4f;
    [SerializeField] private float jackpotChaseSpeed = 18f;
    [SerializeField] private float lightOffset = 0.7f;

    private float chaseTimer;

    private void Update()
    {
        //pachinko machines have lamps that chase around the frame, and they go wild on a jackpot
        float speed = chaseSpeed;
        if (LuckyDiceGameManager.Instance.IsJackpotActive())
        {
            speed = jackpotChaseSpeed;
        }

        //unscaledDeltaTime ignores Time.timeScale, so the lamps keep moving while the game is frozen
        chaseTimer += Time.unscaledDeltaTime * speed;

        for (int i = 0; i < lightSpriteRendererArray.Length; i++)
        {
            //every lamp is a little behind the one before it, which makes the light travel along the wall
            float brightness = (Mathf.Sin(chaseTimer - i * lightOffset) + 1f) / 2f;
            lightSpriteRendererArray[i].color = Color.Lerp(offColor, onColor, brightness);
        }
    }
}
