using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IntroCutsceneUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI captionText;
    [SerializeField] private Button skipButton;
    [SerializeField] [TextArea] private string[] captionLineArray; //one line per cutscene step. TextArea gives a bigger text box in the Inspector

    private void Awake()
    {
        skipButton.onClick.AddListener(() =>
        {
            IntroCutsceneManager.Instance.SkipCutscene();
        });
    }

    private void Start()
    {
        IntroCutsceneManager.Instance.OnStepChanged += IntroCutsceneManager_OnStepChanged;

        Hide();
    }

    private void IntroCutsceneManager_OnStepChanged(object sender, EventArgs e)
    {
        captionText.text = captionLineArray[IntroCutsceneManager.Instance.GetStepIndex()];

        Show();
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
