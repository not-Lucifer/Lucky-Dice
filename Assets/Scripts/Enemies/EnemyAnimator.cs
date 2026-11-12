using System;
using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    //these must match the parameter names in the enemy Animator Controllers
    private const string IS_WALKING = "IsWalking";
    private const string ATTACK = "Attack";

    [SerializeField] private Enemy enemy;
    [SerializeField] private Animator animator;

    private void Start()
    {
        enemy.OnAttacked += Enemy_OnAttacked;
    }

    private void Update()
    {
        //the Animator Controller moves between its Idle and Walk states by reading this bool
        animator.SetBool(IS_WALKING, enemy.IsWalking());
    }

    private void Enemy_OnAttacked(object sender, EventArgs e)
    {
        //a trigger is a bool that switches itself off after the Animator has used it once
        animator.SetTrigger(ATTACK);
    }
}
