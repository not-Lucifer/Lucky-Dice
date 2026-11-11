using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    private const string HIGH_SCORE_TEXT_PREFIX = "HIGH SCORE ";

    [SerializeField] private Button playButton;
    [SerializeField] private TextMeshProUGUI highScoreText;

    private void Awake()
    {
        playButton.onClick.AddListener(() =>
        {
            Loader.Load(Loader.Scene.GameScene);
        });

        Time.timeScale = 1f; //coming here from the pause menu leaves the game frozen otherwise
    }

    private void Start()
    {
        highScoreText.text = HIGH_SCORE_TEXT_PREFIX + ScoreManager.GetSavedHighScore();
    }
}
