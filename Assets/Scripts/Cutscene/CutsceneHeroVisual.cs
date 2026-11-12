using System;
using UnityEngine;

public class CutsceneHeroVisual : MonoBehaviour
{
    //the cutscene steps where the hero changes what he is doing (see the step list on IntroCutsceneManager)
    private const int SHAKE_STEP = 2;
    private const int MONSTERS_STEP = 3;
    private const int DIE_STEP = 4;

    private enum State
    {
        PlayingMachine,
        Startled,
        LookingAround,
        HoldingDie,
    }

    [SerializeField] private Transform bodyTransform;
    [SerializeField] private Transform armPivotTransform;
    [SerializeField] private Transform leftLegTransform;
    [SerializeField] private Transform rightLegTransform;
    [SerializeField] private Vector2 machineDirection = new Vector2(1f, 0.35f);
    [SerializeField] private float breatheSpeed = 3f;
    [SerializeField] private float breatheHeight = 0.03f;
    [SerializeField] private float armSwingSpeed = 7f;
    [SerializeField] private float armSwingAngle = 22f;
    [SerializeField] private float hopSpeed = 16f;
    [SerializeField] private float hopHeight = 0.14f;
    [SerializeField] private float legSwingAngle = 24f;
    [SerializeField] private float lookTimerMAX = 0.75f;

    private State state;
    private float lookTimer;
    private bool isLookingLeft;

    private void Start()
    {
        IntroCutsceneManager.Instance.OnStepChanged += IntroCutsceneManager_OnStepChanged;

        state = State.PlayingMachine;
    }

    private void Update()
    {
        switch (state)
        {
            case State.PlayingMachine:
                //calm breathing, and the arm taps the machine's buttons up and down
                SetFacing(false);
                SetBodyHeight(Mathf.Sin(Time.time * breatheSpeed) * breatheHeight);
                SetLegSwing(0f);
                SetArmDirection(machineDirection, Mathf.Sin(Time.time * armSwingSpeed) * armSwingAngle);
                break;
            case State.Startled:
                //quick little hops with the arm thrown up, legs kicking
                SetBodyHeight(Mathf.Abs(Mathf.Sin(Time.time * hopSpeed)) * hopHeight);
                SetLegSwing(Mathf.Sin(Time.time * hopSpeed) * legSwingAngle);
                SetArmDirection(Vector2.up, Mathf.Sin(Time.time * hopSpeed) * armSwingAngle);
                break;
            case State.LookingAround:
                //turns left and right, because the monsters come from both sides
                lookTimer -= Time.deltaTime;
                if (lookTimer <= 0f)
                {
                    lookTimer = lookTimerMAX;
                    isLookingLeft = !isLookingLeft;
                }

                SetFacing(isLookingLeft);
                SetBodyHeight(Mathf.Sin(Time.time * breatheSpeed * 3f) * breatheHeight); //breathing three times faster reads as panic
                SetLegSwing(Mathf.Sin(Time.time * hopSpeed) * legSwingAngle * 0.4f);

                if (isLookingLeft)
                {
                    SetArmDirection(new Vector2(-1f, 0.2f), 0f);
                }
                else
                {
                    SetArmDirection(new Vector2(1f, 0.2f), 0f);
                }
                break;
            case State.HoldingDie:
                //stands firm and reaches up for the die
                SetFacing(false);
                SetBodyHeight(Mathf.Sin(Time.time * breatheSpeed) * breatheHeight);
                SetLegSwing(0f);
                SetArmDirection(new Vector2(0.45f, 1f), Mathf.Sin(Time.time * breatheSpeed) * 4f); //up and a little to the side, so the arm does not cover the face
                break;
        }
    }

    private void IntroCutsceneManager_OnStepChanged(object sender, EventArgs e)
    {
        int stepIndex = IntroCutsceneManager.Instance.GetStepIndex();

        if (stepIndex == SHAKE_STEP)
        {
            state = State.Startled;
        }
        if (stepIndex == MONSTERS_STEP)
        {
            state = State.LookingAround;
        }
        if (stepIndex == DIE_STEP)
        {
            state = State.HoldingDie;
        }
    }

    private void SetFacing(bool isFacingLeft)
    {
        //a scale of -1 on X mirrors the body, the same trick PlayerVisual uses in the game
        if (isFacingLeft)
        {
            bodyTransform.localScale = new Vector3(-1f, 1f, 1f);
        }
        else
        {
            bodyTransform.localScale = Vector3.one;
        }
    }

    private void SetBodyHeight(float height)
    {
        bodyTransform.localPosition = new Vector3(0f, height, 0f);
    }

    private void SetLegSwing(float angle)
    {
        leftLegTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
        rightLegTransform.localRotation = Quaternion.Euler(0f, 0f, -angle);
    }

    private void SetArmDirection(Vector2 direction, float extraAngle)
    {
        //point the arm's local up along the direction, then turn it a few extra degrees for the swing
        armPivotTransform.up = direction;
        armPivotTransform.Rotate(0f, 0f, extraAngle);
    }
}
