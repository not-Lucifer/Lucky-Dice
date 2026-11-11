using UnityEngine;

[CreateAssetMenu()]
public class ShopItemSO : ScriptableObject
{
    public enum ItemType
    {
        WeaponUpgrade,
        HealthUpgrade,
        Heal,
        ArmorRepair,
        ArmorUpgrade,
        Jackpot,
        RollCooldownUpgrade,
        LoadedDice,
    }

    public ItemType itemType;
    public string itemName;
    public string description;
    public int cost;
    public int costIncreasePerPurchase; //every purchase makes the next one of the same item this much more expensive
    public int amount; //what the item gives: extra max health, extra max armor. Not used by every item type
}
