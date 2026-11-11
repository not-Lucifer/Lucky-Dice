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
    }

    private void Start()
    {
        Player.Instance.OnDied += Player_OnDied;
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
            case State.GameOver:
                break;
        }
    }

    private void Player_OnDied(object sender, EventArgs e)
    {
        state = State.GameOver;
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

    public bool IsGameOver()
    {
        return state == State.GameOver;
    }

    public float GetCountdownToStartTimer()
    {
        return countdownToStartTimer;
    }
}
