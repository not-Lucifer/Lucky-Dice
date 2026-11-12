using UnityEngine;
using UnityEngine.UI;

public class DiceFaceUI : MonoBehaviour
{
    private const int DICE_SIDES = 6;

    //pip order in the array: 0 top left, 1 top right, 2 middle left, 3 center, 4 middle right, 5 bottom left, 6 bottom right
    [SerializeField] private GameObject[] pipArray;
    [SerializeField] private Image dieImage;
    [SerializeField] private float rollTimerMAX = 0.45f;
    [SerializeField] private float rollFaceTimerMAX = 0.06f;
    [SerializeField] private float rollSpinCount = 2f;
    [SerializeField] private float rollHopScale = 1.35f;

    private int diceNumber;
    private float rollTimer;
    private float rollFaceTimer;

    private void Update()
    {
        if (rollTimer <= 0f) return;

        rollTimer -= Time.unscaledDeltaTime; //unscaled, because the third roll of a jackpot freezes the game

        if (rollTimer <= 0f)
        {
            //the roll is over: stand the die up straight and show the real number
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;
            ShowPips(diceNumber);
            return;
        }

        //while rolling, flash a random face a few times per second so the die looks like it is tumbling
        rollFaceTimer -= Time.unscaledDeltaTime;
        if (rollFaceTimer <= 0f)
        {
            rollFaceTimer = rollFaceTimerMAX;
            ShowPips(Random.Range(1, DICE_SIDES + 1));
        }

        float rollNormalized = 1f - rollTimer / rollTimerMAX; //0 at the start of the roll, 1 at the end

        //spin whole turns, so the die ends exactly upright
        transform.localRotation = Quaternion.Euler(0f, 0f, -360f * rollSpinCount * rollNormalized);

        //Sin goes 0 -> 1 -> 0 over half a turn (PI), so the die grows and shrinks back like a hop
        float scale = Mathf.Lerp(1f, rollHopScale, Mathf.Sin(rollNormalized * Mathf.PI));
        transform.localScale = new Vector3(scale, scale, 1f);
    }

    public void RollToDiceNumber(int diceNumber)
    {
        this.diceNumber = diceNumber;
        rollTimer = rollTimerMAX;
        rollFaceTimer = 0f;
    }

    public void SetDiceNumber(int diceNumber)
    {
        //no animation, used when a roll moves to an older reel. 0 shows an empty die
        this.diceNumber = diceNumber;
        rollTimer = 0f;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;
        ShowPips(diceNumber);
    }

    public int GetDiceNumber()
    {
        return diceNumber;
    }

    public void SetColor(Color color)
    {
        dieImage.color = color;
    }

    public Color GetColor()
    {
        return dieImage.color;
    }

    private void ShowPips(int number)
    {
        //the same rules a real die follows: odd numbers have the center pip, and each pair of pips appears from a certain number up
        pipArray[3].SetActive(number % 2 == 1);
        pipArray[0].SetActive(number >= 2);
        pipArray[6].SetActive(number >= 2);
        pipArray[1].SetActive(number >= 4);
        pipArray[5].SetActive(number >= 4);
        pipArray[2].SetActive(number == 6);
        pipArray[4].SetActive(number == 6);
    }
}
