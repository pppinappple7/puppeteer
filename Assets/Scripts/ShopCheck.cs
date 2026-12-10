
using System.Text;
using TMPro;
using UnityEngine;

public class ShopCheck : MonoBehaviour
{
    public int total;

    [SerializeField] Inventory inventory;
    [SerializeField] TextMeshProUGUI listText;
    [SerializeField] TextMeshProUGUI totalText;

    void Update()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (!TryGetTotal(out int calculatedTotal))
        {
            total = 0;

            if (listText != null)
                listText.text = "";

            if (totalText != null)
                totalText.text = "—";

            return;
        }

        total = calculatedTotal;

        StringBuilder builder = new StringBuilder();

        foreach (Inventory.CartItem item in inventory.cart)
        {
            if (!inventory.Catalog.TryGetItem(item.itemId, out ShopProductData product))
                continue;

            builder.Append(product.ProductName)
                .Append(" x")
                .Append(item.amount)
                .Append(" - ")
                .Append((long)product.Price * item.amount)
                .Append('\n');
        }

        if (listText != null)
            listText.text = builder.ToString();

        if (totalText != null)
            totalText.text = total.ToString();
    }

    public bool TryGetTotal(out int result)
    {
        result = 0;

        if (inventory == null ||
            inventory.cart == null ||
            inventory.Catalog == null)
            return false;

        long calculatedTotal = 0;

        foreach (Inventory.CartItem item in inventory.cart)
        {
            if (item == null || item.amount <= 0)
                return false;

            if (!inventory.Catalog.TryGetItem(item.itemId, out ShopProductData product))
                return false;

            if (!product.IsValid())
                return false;

            if (product.ProductType != ShopProductType.Cloth && item.amount != 1)
                return false;

            calculatedTotal += (long)product.Price * item.amount;

            if (calculatedTotal > int.MaxValue)
                return false;
        }

        result = (int)calculatedTotal;
        return true;
    }
    public void SetInventory(Inventory source)
    {
        inventory = source;
    }
}
