using System.Collections.Generic;
using UnityEngine;

public class DollAssembly : MonoBehaviour
{
    private Inventory inventory;

    private readonly Dictionary<PartPicker, Inventory.Part> installedPartsBySlot =
        new Dictionary<PartPicker, Inventory.Part>();

    private readonly Dictionary<PartPicker, GameObject> partViewsBySlot =
        new Dictionary<PartPicker, GameObject>();

    private readonly Dictionary<Transform, Inventory.Clothes> installedClothesByContainer =
        new Dictionary<Transform, Inventory.Clothes>();

    private readonly Dictionary<Transform, GameObject> clothesViewsByContainer =
        new Dictionary<Transform, GameObject>();

    private readonly Dictionary<Transform, PartPicker> clothesSlotsByContainer =
        new Dictionary<Transform, PartPicker>();

    private readonly Dictionary<Inventory.combining, PartPicker> slotByItem =
        new Dictionary<Inventory.combining, PartPicker>();

    public bool IsInstalled(Inventory.combining item)
    {
        return item != null && slotByItem.ContainsKey(item);
    }

    public bool TryGetItemView(
        Customer.Checkables checkable,
        out DollItemView view)
    {
        view = null;

        if (checkable == Customer.Checkables.None)
            return false;

        foreach (KeyValuePair<PartPicker, GameObject> entry in partViewsBySlot)
        {
            if (entry.Key == null ||
                entry.Key.PartCheckable != checkable ||
                entry.Value == null)
                continue;

            view = entry.Value.GetComponentInChildren<DollItemView>(true);

            if (view != null)
                return true;
        }

        PartPicker[] slots = GetComponentsInChildren<PartPicker>(true);

        foreach (PartPicker slot in slots)
        {
            if (slot == null ||
                slot.ClothesCheckable != checkable ||
                slot.ClothesContainer == null)
                continue;

            if (!clothesViewsByContainer.TryGetValue(
                slot.ClothesContainer, out GameObject clothesView))
                continue;

            if (clothesView == null)
                continue;

            view = clothesView.GetComponentInChildren<DollItemView>(true);

            if (view != null)
                return true;
        }

        view = null;
        return false;
    }

    public bool TryInstall(
        Inventory sourceInventory,
        PartPicker slot,
        Inventory.combining item)
    {
        if (!ValidateInventory(sourceInventory) ||
            slot == null ||
            slot.Assembly != this ||
            item == null ||
            !sourceInventory.combiningInventory.Contains(item) ||
            slotByItem.ContainsKey(item) ||
            !slot.CanInstall(sourceInventory, item))
            return false;

        slot.CaptureOriginalVisuals();

        if (!sourceInventory.Catalog.TryGetItem(
            item.itemId, out ShopProductData product))
            return false;

        if (item is Inventory.Part part)
            return TryInstallPart(slot, part, product);

        if (item is Inventory.Clothes clothes)
            return TryInstallClothes(slot, clothes, product);

        return false;
    }

    private bool TryInstallPart(
        PartPicker slot,
        Inventory.Part part,
        ShopProductData product)
    {
        GameObject newView = CreateView(
            product.Prefab,
            slot.PartContainer,
            part.color,
            part.accentColor,
            part.itemId
        );

        if (newView == null)
            return false;

        if (installedPartsBySlot.TryGetValue(
            slot, out Inventory.Part previousPart))
        {
            slotByItem.Remove(previousPart);

            if (partViewsBySlot.TryGetValue(
                slot, out GameObject previousView) &&
                previousView != null)
            {
                Destroy(previousView);
            }
        }

        slot.SetDefaultPartVisible(false);
        slot.SetPartPrice(part.price);

        installedPartsBySlot[slot] = part;
        partViewsBySlot[slot] = newView;
        slotByItem[part] = slot;

        RefreshAssemblyUI();
        return true;
    }

    private bool TryInstallClothes(
        PartPicker slot,
        Inventory.Clothes clothes,
        ShopProductData product)
    {
        Transform container = slot.ClothesContainer;

        GameObject newView = CreateView(
            product.Prefab,
            container,
            clothes.color1,
            clothes.color2,
            clothes.itemId
        );

        if (newView == null)
            return false;

        if (installedClothesByContainer.TryGetValue(
            container, out Inventory.Clothes previousClothes))
        {
            slotByItem.Remove(previousClothes);

            if (clothesViewsByContainer.TryGetValue(
                container, out GameObject previousView) &&
                previousView != null)
            {
                Destroy(previousView);
            }
        }

        slot.SetDefaultClothesVisible(false);
        slot.SetClothesPrice(clothes.price);

        installedClothesByContainer[container] = clothes;
        clothesViewsByContainer[container] = newView;
        clothesSlotsByContainer[container] = slot;

        slotByItem[clothes] = slot;

        RefreshAssemblyUI();
        return true;
    }

    private GameObject CreateView(
        GameObject prefab,
        Transform container,
        Color mainColor,
        Color accentColor,
        string itemId)
    {
        if (prefab == null || container == null)
            return null;

        GameObject instance = Instantiate(prefab, container, false);

        instance.transform.localRotation = Quaternion.identity;

        DollItemView view =
            instance.GetComponentInChildren<DollItemView>(true);

        if (view == null)
        {
            Destroy(instance);
            return null;
        }

        view.Initialize(itemId);
        view.SetColors(mainColor, accentColor);

        return instance;
    }

    public bool TryRemovePart(Inventory sourceInventory, PartPicker slot)
    {
        if (!ValidateInventory(sourceInventory) || slot == null)
            return false;

        if (!installedPartsBySlot.TryGetValue(
            slot, out Inventory.Part part))
            return false;

        if (!sourceInventory.combiningInventory.Contains(part))
            return false;

        if (partViewsBySlot.TryGetValue(
            slot, out GameObject view) && view != null)
        {
            Destroy(view);
        }

        installedPartsBySlot.Remove(slot);
        partViewsBySlot.Remove(slot);
        slotByItem.Remove(part);

        slot.RestoreOriginalPartVisuals();

        RefreshAssemblyUI();
        return true;
    }

    public bool TryRemoveClothes(Inventory sourceInventory, PartPicker slot)
    {
        if (!ValidateInventory(sourceInventory) ||
            slot == null ||
            slot.ClothesContainer == null)
            return false;

        Transform container = slot.ClothesContainer;

        if (!installedClothesByContainer.TryGetValue(
            container, out Inventory.Clothes clothes))
            return false;

        if (!sourceInventory.combiningInventory.Contains(clothes))
            return false;

        if (clothesViewsByContainer.TryGetValue(
            container, out GameObject view) && view != null)
        {
            Destroy(view);
        }

        if (clothesSlotsByContainer.TryGetValue(
            container, out PartPicker owner) && owner != null)
        {
            owner.RestoreOriginalClothesVisuals();
        }

        installedClothesByContainer.Remove(container);
        clothesViewsByContainer.Remove(container);
        clothesSlotsByContainer.Remove(container);
        slotByItem.Remove(clothes);

        RefreshAssemblyUI();
        return true;
    }

    public bool TryRemoveClothes(
        Inventory sourceInventory,
        PartPicker slot,
        out string unused)
    {
        unused = null;
        return TryRemoveClothes(sourceInventory, slot);
    }

    public bool TryCompleteOrder(
        Inventory sourceInventory,
        out string unused)
    {
        unused = null;

        if (!ValidateInventory(sourceInventory))
            return false;

        foreach (Inventory.combining item in slotByItem.Keys)
        {
            if (item == null ||
                !sourceInventory.combiningInventory.Contains(item))
                return false;
        }

        List<Inventory.combining> installedItems =
            new List<Inventory.combining>(slotByItem.Keys);

        foreach (Inventory.combining item in installedItems)
            sourceInventory.combiningInventory.Remove(item);

        foreach (KeyValuePair<PartPicker, GameObject> entry in partViewsBySlot)
        {
            if (entry.Value != null)
                Destroy(entry.Value);

            if (entry.Key != null)
                entry.Key.RestoreOriginalPartVisuals();
        }

        foreach (KeyValuePair<Transform, GameObject> entry in clothesViewsByContainer)
        {
            if (entry.Value != null)
                Destroy(entry.Value);

            if (clothesSlotsByContainer.TryGetValue(
                entry.Key, out PartPicker slot) && slot != null)
            {
                slot.RestoreOriginalClothesVisuals();
            }
        }

        installedPartsBySlot.Clear();
        partViewsBySlot.Clear();
        installedClothesByContainer.Clear();
        clothesViewsByContainer.Clear();
        clothesSlotsByContainer.Clear();
        slotByItem.Clear();

        RefreshAssemblyUI();
        return true;
    }

    private bool ValidateInventory(Inventory sourceInventory)
    {
        if (sourceInventory == null ||
            sourceInventory.Catalog == null ||
            sourceInventory.combiningInventory == null)
            return false;

        if (inventory != null && inventory != sourceInventory)
            return false;

        inventory = sourceInventory;
        return true;
    }

    private void RefreshAssemblyUI()
    {
        CombineSetUp[] panels =
            FindObjectsByType<CombineSetUp>(FindObjectsSortMode.None);

        foreach (CombineSetUp panel in panels)
        {
            if (panel != null)
                panel.Refresh();
        }
    }
}