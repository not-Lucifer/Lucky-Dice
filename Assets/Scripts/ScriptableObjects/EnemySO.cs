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
}
