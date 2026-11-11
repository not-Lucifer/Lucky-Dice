using UnityEngine;

public class DiceProjectile : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 14f;
    [SerializeField] private float lifeTimerMAX = 2f;

    private Vector3 moveDirection;
    private int damage;
    private float lifeTimer;

    public void Setup(Vector2 moveDirection, int damage)
    {
        this.moveDirection = moveDirection;
        this.damage = damage;
    }

    private void Update()
    {
        transform.position += moveDirection * moveSpeed * Time.deltaTime; //to make projectile speed independent of fps

        lifeTimer += Time.deltaTime;
        if (lifeTimer >= lifeTimerMAX)
        {
            Destroy(gameObject); //so shots that miss do not pile up in the scene
        }
    }

    public int GetDamage()
    {
        return damage;
    }
}
