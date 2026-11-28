using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopClothesCard : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] Sprite checkMark;
    [SerializeField] Image TopGraphic;
    [SerializeField] Reputation reputation;
    public int minLevel;
    [SerializeField] Sprite[] medals;
    public string name;
    public GameObject countObj;
    public string type;
    public Mesh mesh1;
    public Mesh mesh2;
    public Inventory inventory;
    float doubleClickTimer;
    public Sprite preview;
    public Sprite icon;
    public GameObject previewObj;
    public string itemId;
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
        int itemPrice, string itemType, Mesh firstMesh, Mesh secondMesh, Sprite itemIcon, Sprite itemPreview,
        string targetItemId = null)
    {
        inventory = targetInventory;
        previewObj = targetPreview;
        itemId = targetItemId;
        name = itemName;
        price = itemPrice;
        type = itemType;
        mesh1 = firstMesh;
        mesh2 = secondMesh;
        icon = itemIcon;
        preview = itemPreview;
    }

    public void open()
    {
        if (doubleClickTimer > 0f)
        {
            ShopCartUtility.AddClothes(inventory, name, price, icon, type, mesh1, mesh2, itemId);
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
        Button buyButton = GetComponent<Button>();
        bool unlocked = reputation != null &&
                        reputation.GetLevel() >= minLevel;
        bool obtained = HasSewingItem(itemId);
        buyButton.interactable = unlocked;

        if (TopGraphic != null)
            TopGraphic.gameObject.SetActive(!unlocked || obtained);
        if (!unlocked)
        {
            TopGraphic.sprite = medals[minLevel];
            TopGraphic.transform.GetChild(0).gameObject.SetActive(true);
            TopGraphic.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = minLevel.ToString();
        }
        if (obtained)
        {
            TopGraphic.sprite = checkMark;
            TopGraphic.transform.GetChild(0).gameObject.SetActive(false);
        }
    }
    bool HasSewingItem(string itemId)
    {
        return inventory.sewings.Exists(item =>
            item != null && item.itemId == itemId);
    }
}
