
using UnityEngine;

public static class SewingService
{
    public static bool TrySewPart(
        Inventory inventory,
        Inventory.SewingCloth cloth1,
        Inventory.SewingCloth cloth2,
        Inventory.SewingPart pattern)
    {
        if (!HasInventory(inventory) ||
            !HasCloths(inventory, cloth1, cloth2) ||
            pattern == null ||
            !inventory.sewings.Contains(pattern))
            return false;

        if (!TryGetProduct(
            inventory,
            pattern.itemId,
            ShopProductType.Pattern,
            out ShopProductData product))
            return false;

        long totalPrice = (long)cloth1.price + cloth2.price + product.Price;

        if (totalPrice > int.MaxValue)
            return false;

        Inventory.Part result = new Inventory.Part
        {
            itemId = pattern.itemId,
            color = cloth1.color,
            accentColor = cloth2.color,
            price = (int)totalPrice
        };

        inventory.combiningInventory.Add(result);
        ConsumeCloths(inventory, cloth1, cloth2);

        return true;
    }

    public static bool TrySewClothes(
        Inventory inventory,
        Inventory.SewingCloth cloth1,
        Inventory.SewingCloth cloth2,
        Inventory.SewingClothes pattern)
    {
        if (!HasInventory(inventory) ||
            !HasCloths(inventory, cloth1, cloth2) ||
            pattern == null ||
            !inventory.sewings.Contains(pattern))
            return false;

        if (!TryGetProduct(
            inventory,
            pattern.itemId,
            ShopProductType.Clothes,
            out ShopProductData product))
            return false;

        long totalPrice = (long)cloth1.price + cloth2.price + product.Price;

        if (totalPrice > int.MaxValue)
            return false;

        Inventory.Clothes result = new Inventory.Clothes
        {
            itemId = pattern.itemId,
            color1 = cloth1.color,
            color2 = cloth2.color,
            price = (int)totalPrice
        };

        inventory.combiningInventory.Add(result);
        ConsumeCloths(inventory, cloth1, cloth2);

        return true;
    }

    static bool HasInventory(Inventory inventory)
    {
        return inventory != null &&
               inventory.Catalog != null &&
               inventory.sewings != null &&
               inventory.combiningInventory != null;
    }

    static bool HasCloths(
        Inventory inventory,
        Inventory.SewingCloth cloth1,
        Inventory.SewingCloth cloth2)
    {
        if (cloth1 == null || cloth2 == null)
            return false;

        if (cloth1 == cloth2)
            return IsAvailable(inventory, cloth1, 2);

        return IsAvailable(inventory, cloth1, 1) &&
               IsAvailable(inventory, cloth2, 1);
    }

    static bool IsAvailable(
        Inventory inventory,
        Inventory.SewingCloth cloth,
        int amount)
    {
        return cloth != null &&
               inventory.sewings.Contains(cloth) &&
               cloth.ammount >= amount;
    }

    static bool TryGetProduct(
        Inventory inventory,
        string itemId,
        ShopProductType type,
        out ShopProductData product)
    {
        product = null;

        if (!inventory.Catalog.TryGetItem(itemId, out product))
            return false;

        return product.ProductType == type && product.IsValid();
    }

    static void ConsumeCloths(
        Inventory inventory,
        Inventory.SewingCloth cloth1,
        Inventory.SewingCloth cloth2)
    {
        if (cloth1 == cloth2)
        {
            ConsumeCloth(inventory, cloth1, 2);
            return;
        }

        ConsumeCloth(inventory, cloth1, 1);
        ConsumeCloth(inventory, cloth2, 1);
    }

    static void ConsumeCloth(
        Inventory inventory,
        Inventory.SewingCloth cloth,
        int amount)
    {
        cloth.ammount -= amount;

        if (cloth.ammount <= 0)
            inventory.sewings.Remove(cloth);
    }
}
