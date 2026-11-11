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
        Shop,
        GameOver,
    }

    [SerializeField] private float countdownToStartTimer = 3f;
    [SerializeField] private float difficultyTimerMAX = 300f; //seconds of play until the difficulty reaches 1, it keeps growing after that

    private State state;
    private float gamePlayingTimer;
    private bool isGamePaused;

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
        GameInput.Instance.OnPauseAction += GameInput_OnPauseAction;
        GameInput.Instance.OnShopAction += GameInput_OnShopAction;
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
                gamePlayingTimer += Time.deltaTime; //counts up, the run is endless and only ends when the player dies
                break;
            case State.Jackpot:
                break;
            case State.Shop:
                break;
            case State.GameOver:
                break;
        }
    }

    private void GameInput_OnPauseAction(object sender, EventArgs e)
    {
        TogglePauseGame();
    }

    private void GameInput_OnShopAction(object sender, EventArgs e)
    {
        ToggleShop();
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

    public void ToggleShop()
    {
        if (state == State.Shop)
        {
            state = State.GamePlaying;
            Time.timeScale = 1f;
            OnStateChanged?.Invoke(this, EventArgs.Empty);
        }
        else if (IsGamePlaying())
        {
            //the shop is its own state, so the game is frozen and nothing else can open on top of it
            state = State.Shop;
            Time.timeScale = 0f;
            OnStateChanged?.Invoke(this, EventArgs.Empty);
        }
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

    public bool IsShopOpen()
    {
        return state == State.Shop;
    }

    public bool IsGameOver()
    {
        return state == State.GameOver;
    }

    public float GetCountdownToStartTimer()
    {
        return countdownToStartTimer;
    }

    public float GetGamePlayingTimer()
    {
        return gamePlayingTimer;
    }

    public float GetDifficulty()
    {
        //0 at the start of the run, 1 after difficultyTimerMAX seconds, 2 after twice that, and so on
        return gamePlayingTimer / difficultyTimerMAX;
    }
}
