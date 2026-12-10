
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopPatternCard : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler
{
    [SerializeField] Sprite checkMark;
    [SerializeField] Image TopGraphic;
    [SerializeField] Reputation reputation;
    [SerializeField] Sprite[] medals;

    public int minLevel;
    public GameObject countObj;
    public string type;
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
        string itemType,
        Sprite itemIcon,
        Sprite itemPreview,
        string targetItemId)
    {
        inventory = targetInventory;
        previewObj = targetPreview;
        itemId = targetItemId;
        itemName = productName;
        price = itemPrice;
        type = itemType;
        icon = itemIcon;
        preview = itemPreview;

        RefreshCount();
    }

    public void open()
    {
        ShopCartUtility.AddPattern(inventory, itemId);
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

        bool obtained = HasSewingItem(itemId);

        if (buyButton != null)
            buyButton.interactable = unlocked && !obtained;

        if (TopGraphic == null)
            return;

        TopGraphic.gameObject.SetActive(!unlocked || obtained);

        if (!unlocked)
        {
            if (minLevel >= 0 && minLevel < medals.Length)
                TopGraphic.sprite = medals[minLevel];

            if (TopGraphic.transform.childCount > 0)
            {
                GameObject levelObject = TopGraphic.transform.GetChild(0).gameObject;
                levelObject.SetActive(true);

                TextMeshProUGUI levelText =
                    levelObject.GetComponent<TextMeshProUGUI>();

                if (levelText != null)
                    levelText.text = minLevel.ToString();
            }
        }
        else if (obtained)
        {
            TopGraphic.sprite = checkMark;

            if (TopGraphic.transform.childCount > 0)
                TopGraphic.transform.GetChild(0).gameObject.SetActive(false);
        }
    }

    bool HasSewingItem(string id)
    {
        return inventory != null &&
               inventory.sewings != null &&
               inventory.sewings.Exists(item => item != null && item.itemId == id);
    }
}
