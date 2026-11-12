using TMPro;
using UnityEngine;

public class CutsceneReelVisual : MonoBehaviour
{
    private const int DICE_SIDES = 6;

    [SerializeField] private TextMeshPro numberText; //TextMeshPro (without UGUI) is text that lives in the world, not on a Canvas
    [SerializeField] private int stopNumber = 6;
    [SerializeField] private float spinTimerMAX; //seconds until this reel stops. 0 means it never stops
    [SerializeField] private float spinFaceTimerMAX = 0.07f;
    [SerializeField] private Color stoppedColor = Color.red;

    private float spinTimer;
    private float spinFaceTimer;
    private bool isStopped;

    private void Update()
    {
        if (isStopped) return;

        spinTimer += Time.deltaTime;

        if (spinTimerMAX > 0f && spinTimer >= spinTimerMAX)
        {
            //the reel locks on its number
            isStopped = true;
            numberText.text = stopNumber.ToString();
            numberText.color = stoppedColor;
            return;
        }

        //a new random number a few times per second looks like a spinning reel
        spinFaceTimer -= Time.deltaTime;
        if (spinFaceTimer <= 0f)
        {
            spinFaceTimer = spinFaceTimerMAX;
            numberText.text = Random.Range(1, DICE_SIDES + 1).ToString();
        }
    }
}
