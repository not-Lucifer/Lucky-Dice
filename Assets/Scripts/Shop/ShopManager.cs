using System;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance { get; private set; }

    public event EventHandler OnMoneyChanged;
    public event EventHandler OnShopItemBought;

    [SerializeField] private ShopItemSO[] shopItemSOArray;

    private int money;
    private Dictionary<ShopItemSO, int> boughtCountDictionary; //how many times each item was bought in this run

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than one ShopManager instance");
        }
        Instance = this;

        boughtCountDictionary = new Dictionary<ShopItemSO, int>();
        foreach (ShopItemSO shopItemSO in shopItemSOArray)
        {
            boughtCountDictionary[shopItemSO] = 0;
        }
    }

    private void Start()
    {
        Enemy.OnAnyEnemyKilled += Enemy_OnAnyEnemyKilled;
    }

    private void Enemy_OnAnyEnemyKilled(object sender, Enemy.OnAnyEnemyKilledEventArgs e)
    {
        money += e.moneyValue;

        OnMoneyChanged?.Invoke(this, EventArgs.Empty);
    }

    public void BuyShopItem(ShopItemSO shopItemSO)
    {
        if (!LuckyDiceGameManager.Instance.IsShopOpen()) return;
        if (!CanBuyShopItem(shopItemSO)) return;

        money -= GetCost(shopItemSO);
        boughtCountDictionary[shopItemSO]++;

        switch (shopItemSO.itemType)
        {
            case ShopItemSO.ItemType.WeaponUpgrade:
                Player.Instance.AddBaseDamageUpgrade();
                break;
            case ShopItemSO.ItemType.HealthUpgrade:
                Player.Instance.IncreaseHealthMax(shopItemSO.amount);
                break;
            case ShopItemSO.ItemType.Heal:
                Player.Instance.HealHealth();
                break;
            case ShopItemSO.ItemType.ArmorRepair:
                Player.Instance.RepairArmor();
                break;
            case ShopItemSO.ItemType.ArmorUpgrade:
                Player.Instance.IncreaseArmorMax(shopItemSO.amount);
                break;
            case ShopItemSO.ItemType.Jackpot:
                JackpotManager.Instance.AddJackpotToken();
                break;
            case ShopItemSO.ItemType.RollCooldownUpgrade:
                DiceManager.Instance.UpgradeRollCooldown();
                break;
            case ShopItemSO.ItemType.LoadedDice:
                DiceManager.Instance.AddLoadedDiceLevel();
                break;
        }

        OnMoneyChanged?.Invoke(this, EventArgs.Empty);
        OnShopItemBought?.Invoke(this, EventArgs.Empty);
    }

    public bool CanBuyShopItem(ShopItemSO shopItemSO)
    {
        if (money < GetCost(shopItemSO))
        {
            return false;
        }

        //healing at full health, repairing full armor or speeding up a roll that is already at its fastest would only waste money
        switch (shopItemSO.itemType)
        {
            case ShopItemSO.ItemType.Heal:
                return !Player.Instance.IsHealthFull();
            case ShopItemSO.ItemType.ArmorRepair:
                return !Player.Instance.IsArmorFull();
            case ShopItemSO.ItemType.RollCooldownUpgrade:
                return !DiceManager.Instance.IsRollCooldownFastest();
            default:
                return true;
        }
    }

    public int GetCost(ShopItemSO shopItemSO)
    {
        return shopItemSO.cost + shopItemSO.costIncreasePerPurchase * boughtCountDictionary[shopItemSO];
    }

    public int GetBoughtCount(ShopItemSO shopItemSO)
    {
        return boughtCountDictionary[shopItemSO];
    }

    public ShopItemSO[] GetShopItemSOArray()
    {
        return shopItemSOArray;
    }

    public int GetMoney()
    {
        return money;
    }
}
