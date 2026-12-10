
using System.Collections.Generic;
using UnityEngine;

public static class ShopPurchaseService
{
    public static void TryBuy(Inventory inventory)
    {
        if (inventory == null ||
            inventory.cart == null ||
            inventory.cart.Count == 0 ||
            inventory.Catalog == null)
            return;

        ShopCheck check = inventory.ShopCheck;

        if (check == null)
            return;

        check.Refresh();

        if (!check.TryGetTotal(out int total))
            return;

        if (inventory.money < total)
        {
            if (inventory.moneyCounter != null)
            {
                Money money = inventory.moneyCounter.GetComponent<Money>();

                if (money != null)
                    money.NotEnough();
            }

            return;
        }

        if (inventory.BoxPrefab == null)
            return;

        if (!TryCreateContents(
            inventory.cart,
            inventory.Catalog,
            out List<Inventory.SewingItem> contents))
            return;

        GameObject boxObject = Object.Instantiate(inventory.BoxPrefab);
        Box box = boxObject.GetComponent<Box>();

        if (box == null)
        {
            Object.Destroy(boxObject);
            return;
        }

        box.contents.AddRange(contents);

        inventory.money -= total;

        if (inventory.moneyCounter != null)
            inventory.moneyCounter.transform.localScale *= 2f;

        HideCartCounters();
        inventory.cart.Clear();

        if (inventory.PlayerMovement != null)
            inventory.PlayerMovement.targetTransform = null;
    }

    static bool TryCreateContents(
        List<Inventory.CartItem> cart,
        ShopCatalog catalog,
        out List<Inventory.SewingItem> contents)
    {
        contents = new List<Inventory.SewingItem>();

        foreach (Inventory.CartItem item in cart)
        {
            if (item == null || item.amount <= 0)
                return false;

            if (!catalog.TryGetItem(item.itemId, out ShopProductData product))
                return false;

            if (!product.IsValid())
                return false;

            if (product.ProductType == ShopProductType.Cloth)
            {
                contents.Add(new Inventory.SewingCloth
                {
                    itemId = item.itemId,
                    price = product.Price,
                    ammount = item.amount,
                    color = product.Color
                });
            }
            else if (product.ProductType == ShopProductType.Pattern)
            {
                if (item.amount != 1)
                    return false;

                contents.Add(new Inventory.SewingPart
                {
                    itemId = item.itemId
                });
            }
            else if (product.ProductType == ShopProductType.Clothes)
            {
                if (item.amount != 1)
                    return false;

                contents.Add(new Inventory.SewingClothes
                {
                    itemId = item.itemId
                });
            }
            else
            {
                return false;
            }
        }

        return true;
    }

    static void HideCartCounters()
    {
        foreach (ShopClothesCard card in
                 Object.FindObjectsByType<ShopClothesCard>(FindObjectsSortMode.None))
        {
            if (card.countObj != null)
                card.countObj.SetActive(false);
        }

        foreach (ShopPatternCard card in
                 Object.FindObjectsByType<ShopPatternCard>(FindObjectsSortMode.None))
        {
            if (card.countObj != null)
                card.countObj.SetActive(false);
        }

        foreach (ShopClothCard card in
                 Object.FindObjectsByType<ShopClothCard>(FindObjectsSortMode.None))
        {
            if (card.countObj != null)
                card.countObj.SetActive(false);
        }
    }
}
