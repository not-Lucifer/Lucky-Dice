using UnityEngine;

public class CutsceneWalkVisual : MonoBehaviour
{
    private const string IS_WALKING = "IsWalking"; //same parameter the enemy Animator Controllers use in the game

    [SerializeField] private Animator animator;
    [SerializeField] private Vector2 moveDirection;
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float moveTimerMAX = 3f;

    private float moveTimer;

    private void Start()
    {
        moveTimer = moveTimerMAX;
        animator.SetBool(IS_WALKING, true);
    }

    private void Update()
    {
        if (moveTimer <= 0f) return;

        moveTimer -= Time.deltaTime;

        //no Rigidbody here, a cutscene actor is only a picture, so moving the transform directly is fine
        transform.position += (Vector3)(moveDirection.normalized * moveSpeed * Time.deltaTime);

        if (moveTimer <= 0f)
        {
            animator.SetBool(IS_WALKING, false); //arrived, stand still
        }
    }
}
