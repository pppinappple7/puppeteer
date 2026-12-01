using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopClothCard : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] Image TopGraphic;
    public int minLevel;
    [SerializeField] Reputation reputation;
    [SerializeField] Sprite[] medals;
    public GameObject countObj;
    public Color color;
    public Inventory inventory;
    float doubleClickTimer;
    public Sprite preview;
    public Sprite icon;
    public GameObject previewObj;
    public string itemId;
    public string name;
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

    public void Configure(Inventory targetInventory, GameObject targetPreview, string itemName,
    int itemPrice, Color itemColor, Sprite itemIcon, Sprite itemPreview, string targetItemId = null)
    {
        inventory = targetInventory;
        previewObj = targetPreview;
        itemId = targetItemId;
        name = itemName;
        price = itemPrice;
        color = itemColor;
        icon = itemIcon;
        preview = itemPreview;

        RefreshCount();
    }

    public void open()
    {
        if (doubleClickTimer > 0f)
        {
            ShopCartUtility.AddCloth(inventory, name, price, icon, color, itemId);
            RefreshCount();
        }

        doubleClickTimer = 0.25f;
        ShopCartUtility.ShowPreview(previewObj, preview, name, price);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Right)
            return;

        int amount = ShopCartUtility.RemoveOne(inventory, name, itemId);
        ShopCartUtility.SetCount(countObj, amount);
    }

    void RefreshCount()
    {
        ShopCartUtility.SetCount(countObj, ShopCartUtility.GetAmount(inventory, name, itemId));
    }
    public void SetUnlockRequirement(int level, Reputation source)
    {
        minLevel = level;
        reputation = source;
        RefreshUnlockState();
    }

    public void RefreshUnlockState()
    {
        Button buyButton=GetComponent<Button>();
        bool unlocked = reputation != null &&
                        reputation.GetLevel() >= minLevel;
       
        buyButton.interactable = unlocked;

        if (TopGraphic != null)
            TopGraphic.gameObject.SetActive(!unlocked);
        if (!unlocked)
        {
            TopGraphic.sprite = medals[minLevel];
            TopGraphic.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text=minLevel.ToString();
        }
    }
    
}
