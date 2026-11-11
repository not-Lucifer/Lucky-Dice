using UnityEngine;

[CreateAssetMenu()]
public class EnemySO : ScriptableObject
{
    public Transform prefab;
    public string enemyName;
    public int healthMAX;
    public float moveSpeed;
    public int damage;
    public float attackTimerMAX;
    public int scoreValue;

    //how much stronger this enemy is at dawn. 2 means +200%, so three times the starting value
    public float healthGrowth;
    public float moveSpeedGrowth;
    public float damageGrowth;
}
