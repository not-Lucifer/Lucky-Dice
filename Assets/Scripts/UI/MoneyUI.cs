using System;
using TMPro;
using UnityEngine;

public class MoneyUI : MonoBehaviour
{
    private const string MONEY_TEXT_PREFIX = "$ ";
    private const string MONEY_TEXT_SUFFIX = "   [B] SHOP";

    [SerializeField] private TextMeshProUGUI moneyText;

    private void Start()
    {
        ShopManager.Instance.OnMoneyChanged += ShopManager_OnMoneyChanged;

        UpdateVisual();
    }

    private void ShopManager_OnMoneyChanged(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        moneyText.text = MONEY_TEXT_PREFIX + ShopManager.Instance.GetMoney() + MONEY_TEXT_SUFFIX;
    }
}
