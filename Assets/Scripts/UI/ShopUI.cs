using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    private const string MONEY_TEXT_PREFIX = "$ ";

    [SerializeField] private Button closeButton;
    [SerializeField] private Transform container;
    [SerializeField] private Transform shopItemTemplate;
    [SerializeField] private TextMeshProUGUI moneyText;

    private List<ShopItemSingleUI> shopItemSingleUIList;

    private void Awake()
    {
        closeButton.onClick.AddListener(() =>
        {
            LuckyDiceGameManager.Instance.ToggleShop();
        });

        shopItemTemplate.gameObject.SetActive(false); //the template is only there to be copied, it is never shown itself
    }

    private void Start()
    {
        LuckyDiceGameManager.Instance.OnStateChanged += LuckyDiceGameManager_OnStateChanged;
        ShopManager.Instance.OnMoneyChanged += ShopManager_OnMoneyChanged;
        ShopManager.Instance.OnShopItemBought += ShopManager_OnShopItemBought;

        //one copy of the template for every item, so a new ShopItemSO shows up without touching the UI
        shopItemSingleUIList = new List<ShopItemSingleUI>();
        foreach (ShopItemSO shopItemSO in ShopManager.Instance.GetShopItemSOArray())
        {
            Transform shopItemTransform = Instantiate(shopItemTemplate, container);
            shopItemTransform.gameObject.SetActive(true);

            ShopItemSingleUI shopItemSingleUI = shopItemTransform.GetComponent<ShopItemSingleUI>();
            shopItemSingleUI.SetShopItemSO(shopItemSO);
            shopItemSingleUIList.Add(shopItemSingleUI);
        }

        Hide();
    }

    private void LuckyDiceGameManager_OnStateChanged(object sender, EventArgs e)
    {
        if (LuckyDiceGameManager.Instance.IsShopOpen())
        {
            UpdateVisual();
            Show();
        }
        else
        {
            Hide();
        }
    }

    private void ShopManager_OnMoneyChanged(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void ShopManager_OnShopItemBought(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        moneyText.text = MONEY_TEXT_PREFIX + ShopManager.Instance.GetMoney();

        foreach (ShopItemSingleUI shopItemSingleUI in shopItemSingleUIList)
        {
            shopItemSingleUI.UpdateVisual();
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
