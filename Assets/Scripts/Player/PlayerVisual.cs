using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private Transform bodyTransform;
    [SerializeField] private Transform armPivotTransform;
    [SerializeField] private Transform leftLegTransform;
    [SerializeField] private Transform rightLegTransform;
    [SerializeField] private float walkSwingSpeed = 14f;
    [SerializeField] private float walkSwingAngle = 28f;
    [SerializeField] private float walkBobHeight = 0.06f;
    [SerializeField] private float idleBreatheSpeed = 3f;
    [SerializeField] private float idleBreatheHeight = 0.025f;

    private float walkTimer;

    private void Update()
    {
        Vector2 aimDirection = player.GetAimDirectionNormalized();

        //the arm with the baton turns so its local up (green arrow) points where the player is aiming
        armPivotTransform.up = aimDirection;

        //a scale of -1 on X mirrors the body, so the character looks left or right without a second set of sprites
        if (aimDirection.x < 0f)
        {
            bodyTransform.localScale = new Vector3(-1f, 1f, 1f);
        }
        else
        {
            bodyTransform.localScale = Vector3.one;
        }

        if (player.IsWalking())
        {
            //Sin goes smoothly between -1 and 1, which swings the legs back and forth in opposite directions
            walkTimer += Time.deltaTime * walkSwingSpeed;
            float swing = Mathf.Sin(walkTimer);

            leftLegTransform.localRotation = Quaternion.Euler(0f, 0f, swing * walkSwingAngle);
            rightLegTransform.localRotation = Quaternion.Euler(0f, 0f, -swing * walkSwingAngle);
            bodyTransform.localPosition = new Vector3(0f, Mathf.Abs(swing) * walkBobHeight, 0f); //small hop on every step
        }
        else
        {
            walkTimer = 0f;
            leftLegTransform.localRotation = Quaternion.identity;
            rightLegTransform.localRotation = Quaternion.identity;

            //standing still, the body rises and falls a tiny bit so the character looks alive and not like a statue
            bodyTransform.localPosition = new Vector3(0f, Mathf.Sin(Time.time * idleBreatheSpeed) * idleBreatheHeight, 0f);
        }
    }
}
