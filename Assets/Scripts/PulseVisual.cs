using UnityEngine;

public class PulseVisual : MonoBehaviour
{
    [SerializeField] private float pulseSpeed = 5f;
    [SerializeField] private float pulseAmount = 0.06f;

    private void Update()
    {
        //grows and shrinks a little, forever. unscaledTime keeps it alive on the frozen jackpot and shop screens
        float scale = 1f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * pulseAmount;
        transform.localScale = new Vector3(scale, scale, 1f);
    }
}
