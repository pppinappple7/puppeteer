
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopClothCard : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler
{
    [SerializeField] Image TopGraphic;
    [SerializeField] Reputation reputation;
    [SerializeField] Sprite[] medals;

    public int minLevel;
    public GameObject countObj;
    public Color color;
    public Inventory inventory;

    float doubleClickTimer;

    public Sprite preview;
    public Sprite icon;
    public GameObject previewObj;
    public string itemId;
    public string itemName;
    public int price;

    void Start()
    {
        RefreshCount();
    }

    void Update()
    {
        if (doubleClickTimer > -10f)
            doubleClickTimer -= Time.deltaTime;
    }

    public void Configure(
        Inventory targetInventory,
        GameObject targetPreview,
        string productName,
        int itemPrice,
        Color itemColor,
        Sprite itemIcon,
        Sprite itemPreview,
        string targetItemId)
    {
        inventory = targetInventory;
        previewObj = targetPreview;
        itemId = targetItemId;
        itemName = productName;
        price = itemPrice;
        color = itemColor;
        icon = itemIcon;
        preview = itemPreview;

        RefreshCount();
    }

    public void open()
    {
        ShopCartUtility.AddCloth(inventory, itemId);
        RefreshCount();

    }
    public void OnPointerEnter(PointerEventData eventData)
    {

        ShopCartUtility.ShowPreview(
            previewObj,
            preview,
            itemName,
            price
        );
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Right)
            return;

        int amount = ShopCartUtility.RemoveOne(inventory, itemName, itemId);
        ShopCartUtility.SetCount(countObj, amount);
    }

    void RefreshCount()
    {
        ShopCartUtility.SetCount(
            countObj,
            ShopCartUtility.GetAmount(inventory, itemName, itemId)
        );
    }

    public void SetUnlockRequirement(int level, Reputation source)
    {
        minLevel = level;
        reputation = source;
        RefreshUnlockState();
    }

    public void RefreshUnlockState()
    {
        Button buyButton = GetComponent<Button>();

        bool unlocked = reputation != null &&
                        reputation.GetLevel() >= minLevel;

        if (buyButton != null)
            buyButton.interactable = unlocked;

        if (TopGraphic == null)
            return;

        TopGraphic.gameObject.SetActive(!unlocked);

        if (!unlocked)
        {
            if (minLevel >= 0 && minLevel < medals.Length)
                TopGraphic.sprite = medals[minLevel];

            if (TopGraphic.transform.childCount > 0)
            {
                TextMeshProUGUI levelText =
                    TopGraphic.transform.GetChild(0).GetComponent<TextMeshProUGUI>();

                if (levelText != null)
                    levelText.text = minLevel.ToString();
            }
        }
    }
}
