using UnityEngine;

public class CutsceneShakeVisual : MonoBehaviour
{
    [SerializeField] private Transform shakeTransform;
    [SerializeField] private float shakeTimerMAX = 1.5f;
    [SerializeField] private float shakeAmount = 0.3f;

    private Vector3 startPosition;
    private float shakeTimer;

    private void Start()
    {
        //Start runs when this object is switched on, so the shake begins the moment its cutscene step starts
        startPosition = shakeTransform.position;
        shakeTimer = shakeTimerMAX;
    }

    private void Update()
    {
        if (shakeTimer <= 0f) return;

        shakeTimer -= Time.deltaTime;

        if (shakeTimer <= 0f)
        {
            shakeTransform.position = startPosition;
            return;
        }

        //a new random offset every frame looks like shaking. It gets smaller as the timer runs out
        Vector2 offset = Random.insideUnitCircle * shakeAmount * (shakeTimer / shakeTimerMAX);
        shakeTransform.position = startPosition + (Vector3)offset;
    }
}
