
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class ShopCartUtility
{
    public static int GetAmount(Inventory inventory, string itemName, string itemId = null)
    {
        Inventory.CartItem item = FindItem(inventory, itemId);
        return item == null ? 0 : Mathf.Max(0, item.amount);
    }

    public static void AddCloth(Inventory inventory, string itemId)
    {
        AddItem(inventory, itemId, ShopProductType.Cloth);
    }

    public static void AddPattern(Inventory inventory, string itemId)
    {
        AddItem(inventory, itemId, ShopProductType.Pattern);
    }

    public static void AddClothes(Inventory inventory, string itemId)
    {
        AddItem(inventory, itemId, ShopProductType.Clothes);
    }

    static void AddItem(
        Inventory inventory,
        string itemId,
        ShopProductType expectedType)
    {
        if (inventory == null ||
            inventory.cart == null ||
            inventory.Catalog == null ||
            !inventory.Catalog.TryGetItem(itemId, out ShopProductData product) ||
            product.ProductType != expectedType ||
            !product.IsValid())
            return;

        Inventory.CartItem existingItem = FindItem(inventory, itemId);

        if (existingItem != null)
        {
            if (expectedType == ShopProductType.Cloth)
            {
                if (existingItem.amount < int.MaxValue)
                    existingItem.amount++;
            }
            else
            {
                existingItem.amount = 1;
            }

            return;
        }

        inventory.cart.Add(new Inventory.CartItem
        {
            itemId = itemId,
            amount = 1
        });
    }

    public static int RemoveOne(
        Inventory inventory,
        string itemName,
        string itemId = null)
    {
        Inventory.CartItem item = FindItem(inventory, itemId);

        if (item == null)
            return 0;

        item.amount--;

        if (item.amount <= 0)
        {
            inventory.cart.Remove(item);
            return 0;
        }

        return item.amount;
    }

    static Inventory.CartItem FindItem(Inventory inventory, string itemId)
    {
        if (inventory == null ||
            inventory.cart == null ||
            string.IsNullOrWhiteSpace(itemId))
            return null;

        foreach (Inventory.CartItem item in inventory.cart)
        {
            if (item != null && item.itemId == itemId)
                return item;
        }

        return null;
    }

    public static void SetCount(GameObject countObject, int amount)
    {
        if (countObject == null)
            return;

        countObject.SetActive(amount > 0);

        if (countObject.transform.childCount == 0)
            return;

        TextMeshProUGUI amountText =
            countObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>();

        if (amountText != null)
            amountText.text = amount.ToString();
    }

    public static void ShowPreview(
        GameObject previewObject,
        Sprite preview,
        string itemName,
        int price)
    {
        if (previewObject == null)
            return;

        Image previewImage = previewObject.GetComponent<Image>();

        if (previewImage != null)
            previewImage.sprite = preview;

        if (previewObject.transform.childCount > 0)
        {
            TextMeshProUGUI nameText =
                previewObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>();

            if (nameText != null)
                nameText.text = itemName;
        }

        if (previewObject.transform.childCount > 1)
        {
            TextMeshProUGUI priceText =
                previewObject.transform.GetChild(1).GetComponent<TextMeshProUGUI>();

            if (priceText != null)
                priceText.text = price.ToString();
        }
    }
}
