using UnityEngine;

public class CutsceneWalkVisual : MonoBehaviour
{
    //same parameters the enemy Animator Controllers use in the game
    private const string IS_WALKING = "IsWalking";
    private const string ATTACK = "Attack";

    [SerializeField] private Animator animator;
    [SerializeField] private Vector2 moveDirection;
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float animatorSpeed = 1f; //plays the clips faster, so fast walkers do not look like they are sliding
    [SerializeField] private float startDelayTimerMAX;
    [SerializeField] private float moveTimerMAX = 3f;
    [SerializeField] private float attackTimerMAX = 1.6f;

    private float startDelayTimer;
    private float moveTimer;
    private float attackTimer;

    private void Start()
    {
        startDelayTimer = startDelayTimerMAX;
        moveTimer = moveTimerMAX;
        attackTimer = attackTimerMAX;

        animator.speed = animatorSpeed;
    }

    private void Update()
    {
        //the monsters do not all start on the same frame, each one waits its own short delay
        if (startDelayTimer > 0f)
        {
            startDelayTimer -= Time.deltaTime;
            return;
        }

        if (moveTimer > 0f)
        {
            moveTimer -= Time.deltaTime;

            animator.SetBool(IS_WALKING, true);

            //no Rigidbody here, a cutscene actor is only a picture, so moving the transform directly is fine
            transform.position += (Vector3)(moveDirection.normalized * moveSpeed * Time.deltaTime);
            return;
        }

        //arrived: stand still and swing at the casino every now and then
        animator.SetBool(IS_WALKING, false);

        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            attackTimer = attackTimerMAX;
            animator.SetTrigger(ATTACK);
        }
    }
}
