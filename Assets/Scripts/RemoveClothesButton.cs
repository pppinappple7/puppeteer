using TMPro;
using UnityEngine;

public class RemoveClothesButton : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private CombineSetUp combineSetUp;
    [SerializeField] private TMP_Text messageText;

    public void RemoveClothes()
    {
        if (inventory == null || combineSetUp == null)
        {
            ShowMessage("Не назначены ссылки для снятия одежды.");
            return;
        }

        PartPicker slot = combineSetUp.ActiveSlot;

        if (slot == null)
        {
            ShowMessage("Сначала выбери часть куклы.");
            return;
        }

        DollAssembly assembly = slot.Assembly;

        if (assembly == null)
        {
            ShowMessage("У выбранной части не найдена DollAssembly.");
            return;
        }

        if (!assembly.TryRemoveClothes(inventory, slot, out string error))
        {
            ShowMessage(error);
            return;
        }

        ShowMessage("Одежда снята.");
    }

    private void ShowMessage(string message)
    {
        if (messageText != null)
            messageText.text = message;
    }
}
