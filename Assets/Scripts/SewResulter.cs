
using UnityEngine;
using UnityEngine.Events;

public class SewResulter : MonoBehaviour
{
    [SerializeField] MeshRenderer interactiveClothBase;
    [SerializeField] SpriteRenderer interactiveClothPatch;
    [SerializeField] UnityEvent immessiveEvent;
    [SerializeField] Inventory inventory;
    [SerializeField] SewSetUp sewSetUp;

    [Header("Preview")]
    [SerializeField] Transform previewContainer;
    [SerializeField] GameObject secondColorPanel;

    public int price;
    public int price1;
    public int price2;
    public Sprite icon;
    public string type;
    public bool clothes;

    Inventory.SewingCloth selectedCloth1;
    Inventory.SewingCloth selectedCloth2;

    Inventory.SewingPart selectedPartPattern;
    Inventory.SewingClothes selectedClothesPattern;

    GameObject previewInstance;
    DollItemView previewView;

    void Awake()
    {
        if (secondColorPanel != null)
            secondColorPanel.SetActive(true);
    }

    public void SelectCloth(Inventory.SewingCloth cloth, bool accent)
    {
        if (cloth == null)
            return;

        if (accent)
        {
            interactiveClothPatch.color=cloth.color;
            selectedCloth2 = cloth;
            price2 = cloth.price;
        }
        else
        {
            interactiveClothBase.material.color = cloth.color;
            selectedCloth1 = cloth;
            price1 = cloth.price;
        }

        ApplyPreviewColors();
    }

    public void SelectPattern(Inventory.SewingPart pattern)
    {
        if (pattern == null ||
            inventory == null ||
            inventory.Catalog == null)
            return;

        if (!inventory.Catalog.TryGetItem(pattern.itemId, out ShopProductData product))
            return;

        if (product.ProductType != ShopProductType.Pattern ||
            !product.IsValid())
            return;

        selectedPartPattern = pattern;
        selectedClothesPattern = null;

        clothes = false;
        price = product.Price;
        type = product.Type;
        icon = product.Icon;

        CreatePreview(product.Prefab);
    }

    public void SelectClothes(Inventory.SewingClothes pattern)
    {
        if (pattern == null ||
            inventory == null ||
            inventory.Catalog == null)
            return;

        if (!inventory.Catalog.TryGetItem(pattern.itemId, out ShopProductData product))
            return;

        if (product.ProductType != ShopProductType.Clothes ||
            !product.IsValid())
            return;

        selectedClothesPattern = pattern;
        selectedPartPattern = null;

        clothes = true;
        price = product.Price;
        type = product.Type;
        icon = product.Icon;

        CreatePreview(product.Prefab);
    }

    void CreatePreview(GameObject prefab)
    {
        ClearPreview();

        if (prefab == null || previewContainer == null)
            return;

        previewInstance = Instantiate(prefab, previewContainer, false);

        previewInstance.transform.localPosition = Vector3.zero;
        previewInstance.transform.localRotation = Quaternion.identity;
        previewInstance.transform.localScale = Vector3.one;

        previewView = previewInstance.GetComponentInChildren<DollItemView>(true);

        ApplyPreviewColors();
    }

    void ApplyPreviewColors()
    {
        if (previewView == null)
            return;

        Color mainColor = selectedCloth1 != null
            ? selectedCloth1.color
            : Color.white;

        Color accentColor = selectedCloth2 != null
            ? selectedCloth2.color
            : Color.white;

        previewView.SetColors(mainColor, accentColor);
    }

    public void Sew()
    {
        bool success;

        if (clothes)
        {
            success = SewingService.TrySewClothes(
                inventory,
                selectedCloth1,
                selectedCloth2,
                selectedClothesPattern
            );
        }
        else
        {
            success = SewingService.TrySewPart(
                inventory,
                selectedCloth1,
                selectedCloth2,
                selectedPartPattern
            );
        }

        if (!success)
            return;

        ResetSelection();

        if (immessiveEvent != null)
            immessiveEvent.Invoke();

        if (sewSetUp != null)
            sewSetUp.Refresh();
    }

    void ResetSelection()
    {
        selectedCloth1 = null;
        selectedCloth2 = null;
        selectedPartPattern = null;
        selectedClothesPattern = null;

        price = 0;
        price1 = 0;
        price2 = 0;
        icon = null;
        type = null;
        clothes = false;

        ClearPreview();
    }

    void ClearPreview()
    {
        if (previewInstance != null)
            Destroy(previewInstance);

        previewInstance = null;
        previewView = null;
    }
}
