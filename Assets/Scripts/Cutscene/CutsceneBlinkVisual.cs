using UnityEngine;

public class CutsceneBlinkVisual : MonoBehaviour
{
    [SerializeField] private GameObject[] blinkGameObjectArray;
    [SerializeField] private float blinkTimerMAX = 0.3f;

    private float blinkTimer;
    private int blinkCount;

    private void Update()
    {
        blinkTimer -= Time.deltaTime;
        if (blinkTimer > 0f) return;

        blinkTimer = blinkTimerMAX;
        blinkCount++;

        //every second lamp is on, and the pattern swaps on each blink, like the chasing bulbs on a casino sign
        for (int i = 0; i < blinkGameObjectArray.Length; i++)
        {
            blinkGameObjectArray[i].SetActive((i + blinkCount) % 2 == 0);
        }
    }
}
