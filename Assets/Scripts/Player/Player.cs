using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }

    public event EventHandler<OnAttackFiredEventArgs> OnAttackFired;
    public class OnAttackFiredEventArgs : EventArgs
    {
        public int diceNumber;
        public int damage;
    }

    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private int baseDamage = 10;
    [SerializeField] private int damagePerUpgrade = 2;
    [SerializeField] private int baseDamageUpgrades; //bought in the shop in M5, change it here to test the formula
    [SerializeField] private float shootPointOffset = 0.7f;
    [SerializeField] private Rigidbody2D playerRigidbody2D;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private DiceProjectile diceProjectilePrefab;

    private Vector2 aimDirection = Vector2.up;

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than one Player instance");
        }
        Instance = this;
    }

    private void Start()
    {
        GameInput.Instance.OnAttackAction += GameInput_OnAttackAction;
    }

    private void Update()
    {
        HandleAim();
    }

    private void FixedUpdate()
    {
        //FixedUpdate runs on the physics clock, so Rigidbody2D changes belong here and not in Update
        HandleMovement();
    }

    private void GameInput_OnAttackAction(object sender, EventArgs e)
    {
        if (!DiceManager.Instance.IsRollReady()) return;

        int diceNumber = DiceManager.Instance.RollDice();
        int damage = (baseDamage + damagePerUpgrade * baseDamageUpgrades) * diceNumber;

        Vector3 shootPosition = transform.position + (Vector3)(aimDirection * shootPointOffset);
        DiceProjectile diceProjectile = Instantiate(diceProjectilePrefab, shootPosition, Quaternion.identity);
        diceProjectile.Setup(aimDirection, damage);

        OnAttackFired?.Invoke(this, new OnAttackFiredEventArgs
        {
            diceNumber = diceNumber,
            damage = damage
        });
    }

    private void HandleMovement()
    {
        Vector2 inputVector = GameInput.Instance.GetMovementVectorNormalized();

        //velocity is already "units per second", so no Time.deltaTime. The physics engine stops the body at walls
        playerRigidbody2D.linearVelocity = inputVector * moveSpeed;
    }

    private void HandleAim()
    {
        //the mouse is in screen pixels, the player is in world units, so convert before comparing
        Vector2 aimWorldPosition = mainCamera.ScreenToWorldPoint(GameInput.Instance.GetAimScreenPosition());
        Vector2 direction = aimWorldPosition - (Vector2)transform.position;

        if (direction != Vector2.zero)
        {
            aimDirection = direction.normalized;
        }
    }

    public Vector2 GetAimDirectionNormalized()
    {
        return aimDirection;
    }
}
