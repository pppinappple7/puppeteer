using System.Collections.Generic;
using UnityEngine;

public class DollAssembly : MonoBehaviour
{
    private Inventory inventory;

    private readonly Dictionary<PartPicker, Inventory.Part> installedPartsBySlot =
        new Dictionary<PartPicker, Inventory.Part>();

    private readonly Dictionary<PartPicker, Inventory.Clothes> installedClothesBySlot =
        new Dictionary<PartPicker, Inventory.Clothes>();

    private readonly Dictionary<Inventory.combining, PartPicker> slotByItem =
        new Dictionary<Inventory.combining, PartPicker>();

    public bool IsInstalled(Inventory.combining item)
    {
        return item != null && slotByItem.ContainsKey(item);
    }

    public bool TryInstall(
        Inventory sourceInventory,
        PartPicker slot,
        Inventory.combining item,
        out string error)
    {
        error = null;

        if (!ValidateInventory(sourceInventory, out error))
            return false;

        if (slot == null)
        {
            error = "The selected assembly slot is missing.";
            return false;
        }

        if (item == null)
        {
            error = "No item was selected.";
            return false;
        }

        if (!sourceInventory.combiningInventory.Contains(item))
        {
            error = "The selected item is no longer in the inventory.";
            return false;
        }

        if (slotByItem.TryGetValue(item, out PartPicker occupiedSlot))
        {
            error = occupiedSlot == slot
                ? "This item is already installed in this slot."
                : "This item is already installed in another slot.";
            return false;
        }

        if (!slot.CanInstall(item, out error))
            return false;

        slot.CaptureOriginalVisuals();

        if (item is Inventory.Part part)
            return TryInstallPart(slot, part, out error);

        if (item is Inventory.Clothes clothes)
            return TryInstallClothes(slot, clothes, out error);

        error = "The selected inventory item has an unsupported type.";
        return false;
    }

    private bool TryInstallPart(PartPicker slot, Inventory.Part part, out string error)
    {
        error = null;
        slot.RestoreOriginalPartVisuals();

        if (!slot.ApplyItem(part, out error))
            return false;

        if (installedPartsBySlot.TryGetValue(slot, out Inventory.Part previousPart))
            slotByItem.Remove(previousPart);

        installedPartsBySlot[slot] = part;
        slotByItem[part] = slot;

        RefreshAssemblyUI();
        return true;
    }

    private bool TryInstallClothes(PartPicker slot, Inventory.Clothes clothes, out string error)
    {
        error = null;
        List<PartPicker> slotsToReplace = new List<PartPicker>();
        List<Inventory.Clothes> clothesToReplace = new List<Inventory.Clothes>();

        foreach (KeyValuePair<PartPicker, Inventory.Clothes> entry in installedClothesBySlot)
        {
            if (entry.Key != null && slot.SharesClothesObjectsWith(entry.Key))
            {
                slotsToReplace.Add(entry.Key);
                clothesToReplace.Add(entry.Value);
            }
        }

        slot.RestoreOriginalClothesVisuals();

        if (!slot.ApplyItem(clothes, out error))
            return false;

        for (int i = 0; i < slotsToReplace.Count; i++)
        {
            installedClothesBySlot.Remove(slotsToReplace[i]);
            slotByItem.Remove(clothesToReplace[i]);
        }

        installedClothesBySlot[slot] = clothes;
        slotByItem[clothes] = slot;

        RefreshAssemblyUI();
        return true;
    }

    public bool TryRemoveClothes(Inventory sourceInventory, PartPicker slot, out string error)
    {
        error = null;

        if (!ValidateInventory(sourceInventory, out error))
            return false;

        if (slot == null)
        {
            error = "The selected assembly slot is missing.";
            return false;
        }

        if (slot.Assembly != this)
        {
            error = "The selected slot does not belong to this doll assembly.";
            return false;
        }

        List<PartPicker> slotsToRemove = new List<PartPicker>();
        List<Inventory.Clothes> clothesToRemove = new List<Inventory.Clothes>();

        foreach (KeyValuePair<PartPicker, Inventory.Clothes> entry in installedClothesBySlot)
        {
            if (entry.Key != null && slot.SharesClothesObjectsWith(entry.Key))
            {
                if (!sourceInventory.combiningInventory.Contains(entry.Value))
                {
                    error = "The installed clothing item is missing from the inventory.";
                    return false;
                }

                slotsToRemove.Add(entry.Key);
                clothesToRemove.Add(entry.Value);
            }
        }

        if (slotsToRemove.Count == 0)
        {
            error = "There is no clothing installed on this slot.";
            return false;
        }

        slot.RestoreOriginalClothesVisuals();

        for (int i = 0; i < slotsToRemove.Count; i++)
        {
            installedClothesBySlot.Remove(slotsToRemove[i]);
            slotByItem.Remove(clothesToRemove[i]);
        }

        RefreshAssemblyUI();
        return true;
    }

    public bool TryCompleteOrder(Inventory sourceInventory, out string error)
    {
        error = null;

        if (!ValidateInventory(sourceInventory, out error))
            return false;

        foreach (KeyValuePair<PartPicker, Inventory.Part> entry in installedPartsBySlot)
        {
            if (entry.Key == null || entry.Value == null)
            {
                error = "The assembly contains a missing part slot or item reference.";
                return false;
            }
        }

        foreach (KeyValuePair<PartPicker, Inventory.Clothes> entry in installedClothesBySlot)
        {
            if (entry.Key == null || entry.Value == null)
            {
                error = "The assembly contains a missing clothing slot or item reference.";
                return false;
            }
        }

        foreach (Inventory.combining item in slotByItem.Keys)
        {
            if (!sourceInventory.combiningInventory.Contains(item))
            {
                error = "An installed item is missing from the inventory.";
                return false;
            }
        }

        List<Inventory.combining> installedItems = new List<Inventory.combining>(slotByItem.Keys);

        foreach (Inventory.combining item in installedItems)
            sourceInventory.combiningInventory.Remove(item);

        foreach (PartPicker slot in installedPartsBySlot.Keys)
        {
            if (slot != null)
                slot.RestoreOriginalPartVisuals();
        }

        List<PartPicker> restoredClothesSlots = new List<PartPicker>();

        foreach (PartPicker slot in installedClothesBySlot.Keys)
        {
            if (slot == null)
                continue;

            bool alreadyRestored = false;

            foreach (PartPicker restoredSlot in restoredClothesSlots)
            {
                if (slot.SharesClothesObjectsWith(restoredSlot))
                {
                    alreadyRestored = true;
                    break;
                }
            }

            if (!alreadyRestored)
            {
                slot.RestoreOriginalClothesVisuals();
                restoredClothesSlots.Add(slot);
            }
        }

        installedPartsBySlot.Clear();
        installedClothesBySlot.Clear();
        slotByItem.Clear();

        RefreshAssemblyUI();
        return true;
    }

    private bool ValidateInventory(Inventory sourceInventory, out string error)
    {
        error = null;

        if (sourceInventory == null)
        {
            error = "Inventory is not assigned.";
            return false;
        }

        if (sourceInventory.combiningInventory == null)
        {
            error = "The combining inventory is not initialized.";
            return false;
        }

        if (inventory != null && inventory != sourceInventory)
        {
            error = "This doll is already linked to a different Inventory.";
            return false;
        }

        inventory = sourceInventory;
        return true;
    }

    private void RefreshAssemblyUI()
    {
        CombineSetUp[] panels = FindObjectsOfType<CombineSetUp>();

        foreach (CombineSetUp panel in panels)
        {
            if (panel != null)
                panel.Refresh();
        }
    }
}
