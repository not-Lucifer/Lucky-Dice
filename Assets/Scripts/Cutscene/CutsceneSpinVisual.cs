using UnityEngine;

public class CutsceneSpinVisual : MonoBehaviour
{
    [SerializeField] private float spinSpeed = 40f; //degrees per second

    private void Update()
    {
        //turns around the Z axis, the axis that points out of the screen in 2D
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
    }
}
