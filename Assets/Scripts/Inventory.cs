
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] PlayerMovement playerMovement;
    [SerializeField] GameObject boxPrefab;
    [SerializeField] ShopCheck check;
    [SerializeField] ShopCatalog catalog;

    public GameObject moneyCounter;
    public int money;

    TextMeshProUGUI moneyText;

    [System.Serializable]
    public abstract class combining
    {
        public string itemId;
    }

    [System.Serializable]
    public class Part : combining
    {
        public int price;
        public Color color;
        public Color accentColor;
    }

    [System.Serializable]
    public class Clothes : combining
    {
        public int price;
        public Color color1;
        public Color color2;
    }

    [System.Serializable]
    public class SewingItem
    {
        public string itemId;
    }

    [System.Serializable]
    public class SewingCloth : SewingItem
    {
        public int price;
        public int ammount;
        public Color color;
    }

    [System.Serializable]
    public class SewingPart : SewingItem
    {
    }

    [System.Serializable]
    public class SewingClothes : SewingItem
    {
    }

    [System.Serializable]
    public class CartItem
    {
        public string itemId;
        public int amount;
    }

    public List<CartItem> cart = new List<CartItem>();

    [SerializeReference]
    public List<SewingItem> sewings = new List<SewingItem>();

    [SerializeReference]
    public List<combining> combiningInventory = new List<combining>();

    internal GameObject BoxPrefab => boxPrefab;
    internal ShopCheck ShopCheck => check;
    internal PlayerMovement PlayerMovement => playerMovement;

    public ShopCatalog Catalog => catalog;

    public void SetCatalog(ShopCatalog source)
    {
        catalog = source;

        if (check != null)
            check.SetInventory(this);
    }

    void Start()
    {
        if (moneyCounter != null)
            moneyText = moneyCounter.GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        if (moneyText != null)
            moneyText.text = money.ToString();
    }

    public void Buy()
    {
        ShopPurchaseService.TryBuy(this);
    }
}
