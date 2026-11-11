using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemSingleUI : MonoBehaviour
{
    private const string COST_TEXT_PREFIX = "BUY  $";
    private const string BOUGHT_COUNT_TEXT_PREFIX = "x";

    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI boughtCountText;
    [SerializeField] private Button buyButton;

    private ShopItemSO shopItemSO;

    private void Awake()
    {
        buyButton.onClick.AddListener(() =>
        {
            ShopManager.Instance.BuyShopItem(shopItemSO);
        });
    }

    public void SetShopItemSO(ShopItemSO shopItemSO)
    {
        this.shopItemSO = shopItemSO;

        nameText.text = shopItemSO.itemName;
        descriptionText.text = shopItemSO.description;

        UpdateVisual();
    }

    public void UpdateVisual()
    {
        costText.text = COST_TEXT_PREFIX + ShopManager.Instance.GetCost(shopItemSO);
        boughtCountText.text = BOUGHT_COUNT_TEXT_PREFIX + ShopManager.Instance.GetBoughtCount(shopItemSO);

        //a Button that is not interactable is greyed out and ignores clicks
        buyButton.interactable = ShopManager.Instance.CanBuyShopItem(shopItemSO);
    }
}
