
using UnityEngine;
using UnityEngine.UI;

public class PartCard : MonoBehaviour
{
    public int price;
    public Color color;
    public Sprite icon;

    public CombineSetUp combineSetUp;
    public Inventory inventory;

    private Inventory.Part partItem;
    private CanvasGroup canvasGroup;
    private float availableAlpha = 1f;
    private bool available = true;

    public void Configure(
        Inventory.Part part,
        CombineSetUp setup,
        Sprite productIcon)
    {
        partItem = part;
        combineSetUp = setup;
        icon = productIcon;

        if (part != null)
        {
            price = part.price;
            color = part.color;
        }
    }

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        availableAlpha = canvasGroup.alpha;
    }

    public void SetAvailable(bool value)
    {
        available = value;

        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();

            if (canvasGroup == null)
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        canvasGroup.interactable = value;
        canvasGroup.blocksRaycasts = value;
        canvasGroup.alpha = value ? availableAlpha : availableAlpha * 0.45f;

        Button[] buttons = GetComponentsInChildren<Button>(true);

        foreach (Button button in buttons)
            button.interactable = value;
    }

    public void Select()
    {
        if (!available || partItem == null || combineSetUp == null)
            return;

        combineSetUp.TryInstallPart(partItem);
    }
}
