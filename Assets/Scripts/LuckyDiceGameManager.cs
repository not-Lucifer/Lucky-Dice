using System;
using UnityEngine;

public class LuckyDiceGameManager : MonoBehaviour
{
    public static LuckyDiceGameManager Instance { get; private set; }

    public event EventHandler OnStateChanged;
    public event EventHandler OnGamePaused;
    public event EventHandler OnGameUnpaused;

    private enum State
    {
        CountdownToStart,
        GamePlaying,
        Jackpot,
        GameOver,
    }

    [SerializeField] private float countdownToStartTimer = 3f;
    [SerializeField] private float gamePlayingTimerMAX = 300f;

    private State state;
    private float gamePlayingTimer;
    private bool isGamePaused;
    private bool isRunWon;

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than one LuckyDiceGameManager instance");
        }
        Instance = this;

        state = State.CountdownToStart;
        gamePlayingTimer = gamePlayingTimerMAX;

        Time.timeScale = 1f; //timeScale is global and survives a scene reload, so make sure a new run never starts paused
    }

    private void Start()
    {
        GameInput.Instance.OnPauseAction += GameInput_OnPauseAction;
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
                gamePlayingTimer -= Time.deltaTime;
                if (gamePlayingTimer <= 0f)
                {
                    //the timer ran out while the player is still alive: dawn has come and the run is won
                    gamePlayingTimer = 0f;
                    isRunWon = true;
                    state = State.GameOver;
                    OnStateChanged?.Invoke(this, EventArgs.Empty);
                }
                break;
            case State.Jackpot:
                break;
            case State.GameOver:
                break;
        }
    }

    private void GameInput_OnPauseAction(object sender, EventArgs e)
    {
        TogglePauseGame();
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

    public void TogglePauseGame()
    {
        if (state != State.GamePlaying) return; //the jackpot and game over screens already stop the game

        isGamePaused = !isGamePaused;
        if (isGamePaused)
        {
            Time.timeScale = 0f;
            OnGamePaused?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            Time.timeScale = 1f;
            OnGameUnpaused?.Invoke(this, EventArgs.Empty);
        }
    }

    public bool IsCountdownToStartActive()
    {
        return state == State.CountdownToStart;
    }

    public bool IsGamePlaying()
    {
        //Update still runs while paused, so pausing has to count as "not playing" for input like shooting
        return state == State.GamePlaying && !isGamePaused;
    }

    public bool IsJackpotActive()
    {
        return state == State.Jackpot;
    }

    public bool IsGameOver()
    {
        return state == State.GameOver;
    }

    public bool IsRunWon()
    {
        return isRunWon;
    }

    public float GetCountdownToStartTimer()
    {
        return countdownToStartTimer;
    }

    public float GetGamePlayingTimer()
    {
        return gamePlayingTimer;
    }

    public float GetGamePlayingTimerNormalized()
    {
        //0 at the start of the run, 1 at dawn. Also used as the difficulty of the run
        return 1f - (gamePlayingTimer / gamePlayingTimerMAX);
    }
}
