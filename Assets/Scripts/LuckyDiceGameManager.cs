using System;
using UnityEngine;

public class LuckyDiceGameManager : MonoBehaviour
{
    public static LuckyDiceGameManager Instance { get; private set; }

    public event EventHandler OnStateChanged;

    private enum State
    {
        CountdownToStart,
        GamePlaying,
        Jackpot,
        GameOver,
    }

    [SerializeField] private float countdownToStartTimer = 3f;

    private State state;

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than one LuckyDiceGameManager instance");
        }
        Instance = this;

        state = State.CountdownToStart;

        Time.timeScale = 1f; //timeScale is global and survives a scene reload, so make sure a new run never starts paused
    }

    private void Start()
    {
        Player.Instance.OnDied += Player_OnDied;
        DiceManager.Instance.OnJackpotTriggered += DiceManager_OnJackpotTriggered;
        JackpotManager.Instance.OnRewardChosen += JackpotManager_OnRewardChosen;
    }

    private void Update()
    {
        switch (state)
        {
            case State.CountdownToStart:
                countdownToStartTimer -= Time.deltaTime;
                if (countdownToStartTimer < 0f)
                {
                    state = State.GamePlaying;
                    OnStateChanged?.Invoke(this, EventArgs.Empty);
                }
                break;
            case State.GamePlaying:
                break;
            case State.Jackpot:
                break;
            case State.GameOver:
                break;
        }
    }

    private void Player_OnDied(object sender, EventArgs e)
    {
        state = State.GameOver;
        OnStateChanged?.Invoke(this, EventArgs.Empty);
    }

    private void DiceManager_OnJackpotTriggered(object sender, EventArgs e)
    {
        state = State.Jackpot;
        Time.timeScale = 0f; //freezes everything that uses Time.deltaTime and the physics, the UI still works
        OnStateChanged?.Invoke(this, EventArgs.Empty);
    }

    private void JackpotManager_OnRewardChosen(object sender, JackpotManager.OnRewardChosenEventArgs e)
    {
        state = State.GamePlaying;
        Time.timeScale = 1f;
        OnStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public bool IsCountdownToStartActive()
    {
        return state == State.CountdownToStart;
    }

    public bool IsGamePlaying()
    {
        return state == State.GamePlaying;
    }

    public bool IsJackpotActive()
    {
        return state == State.Jackpot;
    }

    public bool IsGameOver()
    {
        return state == State.GameOver;
    }

    public float GetCountdownToStartTimer()
    {
        return countdownToStartTimer;
    }
}
