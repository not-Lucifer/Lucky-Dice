using System;
using UnityEngine;

public class IntroCutsceneManager : MonoBehaviour
{
    public static IntroCutsceneManager Instance { get; private set; }

    public event EventHandler OnStepChanged;

    [SerializeField] private GameObject stageGameObject;
    [SerializeField] private GameObject[] stepGameObjectArray; //one entry per step: what appears on the stage at that step. An entry can be left empty
    [SerializeField] private float[] stepTimerMAXArray; //how many seconds each step stays on screen, same order as the array above

    private bool isCutscenePlaying;
    private int stepIndex;
    private float stepTimer;

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than one IntroCutsceneManager instance");
        }
        Instance = this;

        //the stage waits switched off behind the main menu until Play is pressed
        stageGameObject.SetActive(false);
    }

    private void Update()
    {
        if (!isCutscenePlaying) return;

        stepTimer -= Time.deltaTime;
        if (stepTimer <= 0f)
        {
            stepIndex++;

            if (stepIndex >= stepGameObjectArray.Length)
            {
                EndCutscene();
            }
            else
            {
                ShowStep();
            }
        }
    }

    public void StartCutscene()
    {
        isCutscenePlaying = true;
        stepIndex = 0;
        stageGameObject.SetActive(true);

        ShowStep();
    }

    public void SkipCutscene()
    {
        EndCutscene();
    }

    public int GetStepIndex()
    {
        return stepIndex;
    }

    private void ShowStep()
    {
        stepTimer = stepTimerMAXArray[stepIndex];

        //things from earlier steps stay on the stage, each step only adds to the picture
        if (stepGameObjectArray[stepIndex] != null)
        {
            stepGameObjectArray[stepIndex].SetActive(true);
        }

        OnStepChanged?.Invoke(this, EventArgs.Empty);
    }

    private void EndCutscene()
    {
        isCutscenePlaying = false;

        Loader.Load(Loader.Scene.GameScene);
    }
}
