
using UnityEngine;
using UnityEngine.UI;

public class CombineSetUp : MonoBehaviour
{
    public MeshRenderer tagetmesh;
    public MeshFilter tagetFilter;
    public MeshRenderer tagetmesh1;
    public MeshFilter tagetFilter1;
    public MeshRenderer tagetmesh2;
    public MeshFilter tagetFilter2;
    public string type;

    [SerializeField] private GameObject partCardPrefub;
    [SerializeField] private Transform partContentBox;
    [SerializeField] private GameObject clothesCardPrefub;
    [SerializeField] private Transform clothesContentBox;
    [SerializeField] private Inventory inventory;

    private PartPicker activeSlot;

    public PartPicker ActiveSlot => activeSlot;

    public void SelectSlot(PartPicker slot)
    {
        if (slot == null)
            return;

        activeSlot = slot;
        type = slot.Type;

        tagetmesh = slot.MainRenderer;
        tagetFilter = slot.MainFilter;

        GameObject first = slot.ClothesObject1;
        GameObject second = slot.ClothesObject2;

        tagetmesh1 = first != null
            ? first.GetComponent<MeshRenderer>()
            : null;

        tagetFilter1 = first != null
            ? first.GetComponent<MeshFilter>()
            : null;

        tagetmesh2 = second != null
            ? second.GetComponent<MeshRenderer>()
            : null;

        tagetFilter2 = second != null
            ? second.GetComponent<MeshFilter>()
            : null;

        Refresh();
    }

    public void Refresh()
    {
        ClearContainer(partContentBox);
        ClearContainer(clothesContentBox);

        if (inventory == null ||
            inventory.Catalog == null ||
            activeSlot == null)
            return;

        DollAssembly assembly = activeSlot.Assembly;

        int partIndex = 0;
        int clothesIndex = 0;

        foreach (Inventory.combining item in inventory.combiningInventory)
        {
            if (item is Inventory.Part part)
            {
                if (!inventory.Catalog.TryGetItem(
                    part.itemId, out ShopProductData product))
                    continue;

                if (product.ProductType != ShopProductType.Pattern ||
                    product.Type != type ||
                    !product.IsValid())
                    continue;

                CreatePartCard(part, product, partIndex++, assembly);
            }
            else if (item is Inventory.Clothes clothes)
            {
                if (!inventory.Catalog.TryGetItem(
                    clothes.itemId, out ShopProductData product))
                    continue;

                if (product.ProductType != ShopProductType.Clothes ||
                    product.Type != type ||
                    !product.IsValid())
                    continue;

                CreateClothesCard(clothes, product, clothesIndex++, assembly);
            }
        }
    }

    public bool TryInstallPart(Inventory.Part part)
    {
        return TryInstall(part);
    }

    public bool TryInstallClothes(Inventory.Clothes clothes)
    {
        return TryInstall(clothes);
    }

    private bool TryInstall(Inventory.combining item)
    {
        if (activeSlot == null || activeSlot.Assembly == null)
            return false;

        return activeSlot.Assembly.TryInstall(inventory, activeSlot, item);
    }

    private void CreatePartCard(
        Inventory.Part part,
        ShopProductData product,
        int index,
        DollAssembly assembly)
    {
        if (partCardPrefub == null || partContentBox == null)
            return;

        GameObject spawnedCard = Instantiate(partCardPrefub, partContentBox);

        spawnedCard.transform.SetAsFirstSibling();
        SetCardPosition(spawnedCard, index);

        PartCard card = spawnedCard.GetComponent<PartCard>();

        if (card == null)
        {
            Destroy(spawnedCard);
            return;
        }

        card.Configure(part, this, product.Icon);
        card.SetAvailable(assembly != null && !assembly.IsInstalled(part));

        Image image = GetCardImage(spawnedCard);

        if (image != null)
        {
            image.sprite = product.Icon;
            image.color = part.color;
        }
    }

    private void CreateClothesCard(
        Inventory.Clothes clothes,
        ShopProductData product,
        int index,
        DollAssembly assembly)
    {
        if (clothesCardPrefub == null || clothesContentBox == null)
            return;

        GameObject spawnedCard = Instantiate(clothesCardPrefub, clothesContentBox);

        spawnedCard.transform.SetAsFirstSibling();
        SetCardPosition(spawnedCard, index);

        ClothesCard card = spawnedCard.GetComponent<ClothesCard>();

        if (card == null)
        {
            Destroy(spawnedCard);
            return;
        }

        card.Configure(clothes, this, product.Icon);
        card.SetAvailable(assembly != null && !assembly.IsInstalled(clothes));

        Image image = GetCardImage(spawnedCard);

        if (image != null)
        {
            image.sprite = product.Icon;
            image.color = clothes.color1;
        }
    }

    private Image GetCardImage(GameObject card)
    {
        if (card.transform.childCount == 0)
            return null;

        return card.transform.GetChild(0).GetComponent<Image>();
    }

    private void ClearContainer(Transform container)
    {
        if (container == null)
            return;

        for (int i = container.childCount - 1; i >= 0; i--)
            Destroy(container.GetChild(i).gameObject);
    }

    private void SetCardPosition(GameObject card, int index)
    {
        int x = index % 2;
        int y = index / 2;

        card.transform.localPosition = new Vector2(
            75 - 37.22f + x * 75,
            -50 - 75 * y
        );
    }
}
