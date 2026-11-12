using UnityEngine;

public class CutscenePopVisual : MonoBehaviour
{
    [SerializeField] private Vector3 endLocalPosition;
    [SerializeField] private float startDelayTimerMAX = 0.5f;
    [SerializeField] private float popTimerMAX = 0.9f;
    [SerializeField] private float arcHeight = 2f;
    [SerializeField] private float spinCount = 3f;
    [SerializeField] private float startScale = 0.3f;
    [SerializeField] private float bobSpeed = 4f;
    [SerializeField] private float bobHeight = 0.08f;

    private Vector3 startLocalPosition;
    private float startDelayTimer;
    private float popTimer;

    private void Start()
    {
        startLocalPosition = transform.localPosition;
        startDelayTimer = startDelayTimerMAX;

        transform.localScale = Vector3.zero; //invisible until it pops out
    }

    private void Update()
    {
        if (startDelayTimer > 0f)
        {
            startDelayTimer -= Time.deltaTime;
            return;
        }

        if (popTimer < popTimerMAX)
        {
            popTimer += Time.deltaTime;
            float popNormalized = Mathf.Clamp01(popTimer / popTimerMAX); //0 at the machine, 1 at the end spot

            //Lerp moves in a straight line, the Sin term lifts the middle of the flight so the path becomes an arc
            Vector3 position = Vector3.Lerp(startLocalPosition, endLocalPosition, popNormalized);
            position.y += Mathf.Sin(popNormalized * Mathf.PI) * arcHeight;
            transform.localPosition = position;

            //whole turns, so the die lands upright
            transform.localRotation = Quaternion.Euler(0f, 0f, -360f * spinCount * popNormalized);

            float scale = Mathf.Lerp(startScale, 1f, popNormalized);
            transform.localScale = new Vector3(scale, scale, 1f);
            return;
        }

        //landed: float gently in place
        transform.localPosition = endLocalPosition + new Vector3(0f, Mathf.Sin(Time.time * bobSpeed) * bobHeight, 0f);
    }
}
