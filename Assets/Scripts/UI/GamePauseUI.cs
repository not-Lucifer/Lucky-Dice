using System;
using UnityEngine;
using UnityEngine.UI;

public class GamePauseUI : MonoBehaviour
{
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;

    private void Awake()
    {
        resumeButton.onClick.AddListener(() =>
        {
            LuckyDiceGameManager.Instance.TogglePauseGame();
        });
        mainMenuButton.onClick.AddListener(() =>
        {
            Loader.Load(Loader.Scene.MainMenuScene);
        });
    }

    private void Start()
    {
        LuckyDiceGameManager.Instance.OnGamePaused += LuckyDiceGameManager_OnGamePaused;
        LuckyDiceGameManager.Instance.OnGameUnpaused += LuckyDiceGameManager_OnGameUnpaused;

        Hide();
    }

    private void LuckyDiceGameManager_OnGamePaused(object sender, EventArgs e)
    {
        Show();
    }

    private void LuckyDiceGameManager_OnGameUnpaused(object sender, EventArgs e)
    {
        Hide();
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
