
using System.Collections.Generic;

public static class InventorySaveMapper
{
    public static bool TryCreate(
        Inventory inventory,
        ShopCatalog catalog,
        out InventorySaveData saveData,
        out string error)
    {
        saveData = null;
        error = null;

        if (inventory == null ||
            catalog == null ||
            inventory.sewings == null ||
            inventory.combiningInventory == null ||
            !catalog.TryValidateIds())
            return false;

        InventorySaveData result = new InventorySaveData
        {
            money = inventory.money
        };

        foreach (Inventory.SewingItem item in inventory.sewings)
        {
            if (!TryCreateSewingEntry(item, catalog, out InventoryItemSaveData entry))
                return false;

            result.sewingItems.Add(entry);
        }

        foreach (Inventory.combining item in inventory.combiningInventory)
        {
            if (!TryCreateCombiningEntry(item, catalog, out InventoryItemSaveData entry))
                return false;

            result.combiningItems.Add(entry);
        }

        saveData = result;
        return true;
    }

    public static bool TryRestore(
        Inventory inventory,
        ShopCatalog catalog,
        InventorySaveData saveData,
        out string error)
    {
        error = null;

        if (inventory == null || catalog == null || saveData == null)
            return false;

        if (!catalog.TryValidateIds())
            return false;

        saveData.EnsureCollections();

        List<Inventory.SewingItem> sewingItems =
            new List<Inventory.SewingItem>();

        List<Inventory.combining> combiningItems =
            new List<Inventory.combining>();

        foreach (InventoryItemSaveData entry in saveData.sewingItems)
        {
            if (!TryRestoreSewingEntry(entry, catalog, out Inventory.SewingItem item))
                return false;

            sewingItems.Add(item);
        }

        foreach (InventoryItemSaveData entry in saveData.combiningItems)
        {
            if (!TryRestoreCombiningEntry(entry, catalog, out Inventory.combining item))
                return false;

            combiningItems.Add(item);
        }

        inventory.money = saveData.money;

        if (inventory.sewings == null)
            inventory.sewings = new List<Inventory.SewingItem>();
        else
            inventory.sewings.Clear();

        if (inventory.combiningInventory == null)
            inventory.combiningInventory = new List<Inventory.combining>();
        else
            inventory.combiningInventory.Clear();

        inventory.sewings.AddRange(sewingItems);
        inventory.combiningInventory.AddRange(combiningItems);

        if (inventory.cart != null)
            inventory.cart.Clear();

        return true;
    }

    static bool TryCreateSewingEntry(
        Inventory.SewingItem item,
        ShopCatalog catalog,
        out InventoryItemSaveData entry)
    {
        entry = null;

        if (item == null)
            return false;

        if (item is Inventory.SewingCloth cloth)
        {
            if (cloth.ammount <= 0 ||
                cloth.price < 0 ||
                !TryResolve(catalog, cloth.itemId, ShopProductType.Cloth, out _))
                return false;

            entry = new InventoryItemSaveData
            {
                itemId = cloth.itemId,
                itemKind = InventoryItemKind.SewingCloth,
                amount = cloth.ammount,
                price = cloth.price,
                color1 = cloth.color
            };

            return true;
        }

        if (item is Inventory.SewingPart)
        {
            if (!TryResolve(catalog, item.itemId, ShopProductType.Pattern, out _))
                return false;

            entry = new InventoryItemSaveData
            {
                itemId = item.itemId,
                itemKind = InventoryItemKind.SewingPart,
                amount = 1
            };

            return true;
        }

        if (item is Inventory.SewingClothes)
        {
            if (!TryResolve(catalog, item.itemId, ShopProductType.Clothes, out _))
                return false;

            entry = new InventoryItemSaveData
            {
                itemId = item.itemId,
                itemKind = InventoryItemKind.SewingClothes,
                amount = 1
            };

            return true;
        }

        return false;
    }

    static bool TryCreateCombiningEntry(
        Inventory.combining item,
        ShopCatalog catalog,
        out InventoryItemSaveData entry)
    {
        entry = null;

        if (item == null)
            return false;

        if (item is Inventory.Part part)
        {
            if (part.price < 0 ||
                !TryResolve(catalog, part.itemId, ShopProductType.Pattern, out _))
                return false;

            entry = new InventoryItemSaveData
            {
                itemId = part.itemId,
                itemKind = InventoryItemKind.CombiningPart,
                amount = 1,
                price = part.price,
                color1 = part.color,
                color2 = part.accentColor
            };

            return true;
        }

        if (item is Inventory.Clothes clothes)
        {
            if (clothes.price < 0 ||
                !TryResolve(catalog, clothes.itemId, ShopProductType.Clothes, out _))
                return false;

            entry = new InventoryItemSaveData
            {
                itemId = clothes.itemId,
                itemKind = InventoryItemKind.CombiningClothes,
                amount = 1,
                price = clothes.price,
                color1 = clothes.color1,
                color2 = clothes.color2
            };

            return true;
        }

        return false;
    }

    static bool TryRestoreSewingEntry(
        InventoryItemSaveData entry,
        ShopCatalog catalog,
        out Inventory.SewingItem item)
    {
        item = null;

        if (entry == null || entry.price < 0)
            return false;

        if (entry.itemKind == InventoryItemKind.SewingCloth)
        {
            if (entry.amount <= 0 ||
                !TryResolve(catalog, entry.itemId, ShopProductType.Cloth, out _))
                return false;

            item = new Inventory.SewingCloth
            {
                itemId = entry.itemId,
                price = entry.price,
                ammount = entry.amount,
                color = entry.color1
            };

            return true;
        }

        if (entry.amount != 1)
            return false;

        if (entry.itemKind == InventoryItemKind.SewingPart)
        {
            if (!TryResolve(catalog, entry.itemId, ShopProductType.Pattern, out _))
                return false;

            item = new Inventory.SewingPart
            {
                itemId = entry.itemId
            };

            return true;
        }

        if (entry.itemKind == InventoryItemKind.SewingClothes)
        {
            if (!TryResolve(catalog, entry.itemId, ShopProductType.Clothes, out _))
                return false;

            item = new Inventory.SewingClothes
            {
                itemId = entry.itemId
            };

            return true;
        }

        return false;
    }

    static bool TryRestoreCombiningEntry(
        InventoryItemSaveData entry,
        ShopCatalog catalog,
        out Inventory.combining item)
    {
        item = null;

        if (entry == null || entry.price < 0 || entry.amount != 1)
            return false;

        if (entry.itemKind == InventoryItemKind.CombiningPart)
        {
            if (!TryResolve(catalog, entry.itemId, ShopProductType.Pattern, out _))
                return false;

            item = new Inventory.Part
            {
                itemId = entry.itemId,
                price = entry.price,
                color = entry.color1,
                accentColor = entry.color2
            };

            return true;
        }

        if (entry.itemKind == InventoryItemKind.CombiningClothes)
        {
            if (!TryResolve(catalog, entry.itemId, ShopProductType.Clothes, out _))
                return false;

            item = new Inventory.Clothes
            {
                itemId = entry.itemId,
                price = entry.price,
                color1 = entry.color1,
                color2 = entry.color2
            };

            return true;
        }

        return false;
    }

    static bool TryResolve(
        ShopCatalog catalog,
        string itemId,
        ShopProductType expectedType,
        out ShopProductData product)
    {
        product = null;

        if (catalog == null ||
            string.IsNullOrWhiteSpace(itemId) ||
            !catalog.TryGetItem(itemId, out product))
            return false;

        if (product.ProductType != expectedType || !product.IsValid())
        {
            product = null;
            return false;
        }

        return true;
    }
}
