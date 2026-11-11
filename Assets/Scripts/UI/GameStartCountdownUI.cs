using System;
using TMPro;
using UnityEngine;

public class GameStartCountdownUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countdownText;

    private void Start()
    {
        LuckyDiceGameManager.Instance.OnStateChanged += LuckyDiceGameManager_OnStateChanged;

        UpdateVisual();
    }

    private void Update()
    {
        countdownText.text = Mathf.CeilToInt(LuckyDiceGameManager.Instance.GetCountdownToStartTimer()).ToString();
    }

    private void LuckyDiceGameManager_OnStateChanged(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (LuckyDiceGameManager.Instance.IsCountdownToStartActive())
        {
            Show();
        }
        else
        {
            Hide();
        }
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
