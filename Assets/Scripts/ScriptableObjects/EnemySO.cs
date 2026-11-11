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
    public int moneyValue;

    //how much stronger this enemy gets per 1 difficulty. 2 means +200%, so three times the starting value at difficulty 1
    public float healthGrowth;
    public float moveSpeedGrowth;
    public float damageGrowth;
}
