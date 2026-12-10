
using UnityEngine;
using UnityEngine.UI;

public class SewSetUp : MonoBehaviour
{
    [SerializeField] private SewResulter sewResulter;

    [SerializeField] private GameObject clothCardPrefub;
    [SerializeField] private Transform clothContentBox;
    [SerializeField] private Transform clothContentBox2;

    [SerializeField] private GameObject patternCardPrefub;
    [SerializeField] private Transform patternContentBox;

    [SerializeField] private GameObject clothesCardPrefub;
    [SerializeField] private Transform clothesContentBox;

    [SerializeField] private Inventory inventory;

    public void Refresh()
    {
        if (inventory == null || inventory.Catalog == null)
            return;

        ClearContainer(clothContentBox);
        ClearContainer(clothContentBox2);
        ClearContainer(patternContentBox);
        ClearContainer(clothesContentBox);

        int clothIndex = 0;
        int accentIndex = 0;
        int patternIndex = 0;
        int clothesIndex = 0;

        foreach (Inventory.SewingItem item in inventory.sewings)
        {
            if (item is Inventory.SewingCloth cloth)
            {
                if (!TryGetProduct(cloth.itemId, ShopProductType.Cloth, out ShopProductData product))
                    continue;

                CreateClothCard(
                    cloth,
                    product,
                    clothContentBox,
                    false,
                    clothIndex++
                );

                CreateClothCard(
                    cloth,
                    product,
                    clothContentBox2,
                    true,
                    accentIndex++
                );
            }
            else if (item is Inventory.SewingPart pattern)
            {
                if (!TryGetProduct(pattern.itemId, ShopProductType.Pattern, out ShopProductData product))
                    continue;

                CreatePatternCard(pattern, product, patternIndex++);
            }
            else if (item is Inventory.SewingClothes clothes)
            {
                if (!TryGetProduct(clothes.itemId, ShopProductType.Clothes, out ShopProductData product))
                    continue;

                CreateClothesCard(clothes, product, clothesIndex++);
            }
        }
    }

    bool TryGetProduct(string itemId, ShopProductType type, out ShopProductData product)
    {
        product = null;

        if (!inventory.Catalog.TryGetItem(itemId, out product))
            return false;

        return product.ProductType == type && product.IsValid();
    }

    void CreateClothCard(
        Inventory.SewingCloth cloth,
        ShopProductData product,
        Transform container,
        bool accent,
        int index)
    {
        if (cloth.ammount <= 0 || container == null || clothCardPrefub == null)
            return;

        GameObject spawnedCard = Instantiate(clothCardPrefub, container);
        spawnedCard.transform.SetAsFirstSibling();

        SetCardPosition(spawnedCard, index);

        SewClothCard card = spawnedCard.GetComponent<SewClothCard>();

        if (card == null)
        {
            Destroy(spawnedCard);
            return;
        }

        card.accent = accent;
        card.price = cloth.price;
        card.name = product.ProductName;
        card.color = cloth.color;
        card.inventory = inventory;
        card.icon = product.Icon;
        card.ammount = cloth.ammount;
        card.sewResulter = sewResulter;
        card.sewingCloth = cloth;

        card.UpdateAmountText();
        SetCardIcon(spawnedCard, product.Icon);
    }

    void CreatePatternCard(
        Inventory.SewingPart pattern,
        ShopProductData product,
        int index)
    {
        if (patternCardPrefub == null || patternContentBox == null)
            return;

        GameObject spawnedCard = Instantiate(patternCardPrefub, patternContentBox);
        spawnedCard.transform.SetAsFirstSibling();

        SetCardPosition(spawnedCard, index);

        SewPatternCard card = spawnedCard.GetComponent<SewPatternCard>();

        if (card == null)
        {
            Destroy(spawnedCard);
            return;
        }

        card.type = product.Type;
        card.name = product.ProductName;
        card.inventory = inventory;
        card.icon = product.Icon;
        card.sewResulter = sewResulter;
        card.price = product.Price;
        card.sewingPart = pattern;

        SetCardIcon(spawnedCard, product.Icon);
    }

    void CreateClothesCard(
        Inventory.SewingClothes clothes,
        ShopProductData product,
        int index)
    {
        if (clothesCardPrefub == null || clothesContentBox == null)
            return;

        GameObject spawnedCard = Instantiate(clothesCardPrefub, clothesContentBox);
        spawnedCard.transform.SetAsFirstSibling();

        SetCardPosition(spawnedCard, index);

        SewClothesCard card = spawnedCard.GetComponent<SewClothesCard>();

        if (card == null)
        {
            Destroy(spawnedCard);
            return;
        }

        card.type = product.Type;
        card.name = product.ProductName;
        card.inventory = inventory;
        card.icon = product.Icon;
        card.price = product.Price;
        card.sewResulter = sewResulter;
        card.sewingClothes = clothes;

        SetCardIcon(spawnedCard, product.Icon);
    }

    void SetCardIcon(GameObject card, Sprite icon)
    {
        if (card.transform.childCount == 0)
            return;

        Image image = card.transform.GetChild(0).GetComponent<Image>();

        if (image != null)
            image.sprite = icon;
    }

    void ClearContainer(Transform container)
    {
        if (container == null)
            return;

        for (int i = container.childCount - 1; i >= 0; i--)
            Destroy(container.GetChild(i).gameObject);
    }

    void SetCardPosition(GameObject card, int index)
    {
        int x = index % 3;
        int y = index / 3;

        card.transform.localPosition = new Vector2(
            75 - 37.22f + x * 75,
            -50 - 75 * y
        );
    }
}
