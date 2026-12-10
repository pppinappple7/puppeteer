
using System.Collections.Generic;
using UnityEngine;

public enum ShopProductType
{
    Cloth,
    Pattern,
    Clothes
}

public class ShopProductData
{
    public string ItemId { get; }
    public string ProductName { get; }
    public ShopProductType ProductType { get; }
    public int Price { get; }
    public Sprite Icon { get; }
    public Sprite Preview { get; }
    public Color Color { get; }
    public string Type { get; }
    public GameObject Prefab { get; }

    public ShopProductData(ShopSetUp.ClothInfo info)
    {
        ItemId = info.itemId;
        ProductName = info.name;
        ProductType = ShopProductType.Cloth;
        Price = info.price;
        Icon = info.icon;
        Preview = info.preview;
        Color = info.color;
    }

    public ShopProductData(ShopSetUp.PatternInfo info)
    {
        ItemId = info.itemId;
        ProductName = info.name;
        ProductType = ShopProductType.Pattern;
        Price = info.price;
        Icon = info.icon;
        Preview = info.preview;
        Type = info.type;
        Prefab = info.prefab;
    }

    public ShopProductData(ShopSetUp.ClothesInfo info)
    {
        ItemId = info.itemId;
        ProductName = info.name;
        ProductType = ShopProductType.Clothes;
        Price = info.price;
        Icon = info.icon;
        Preview = info.preview;
        Type = info.type;
        Prefab = info.prefab;
    }

    public bool IsValid()
    {
        if (string.IsNullOrWhiteSpace(ProductName) || Price < 0)
            return false;

        if (ProductType == ShopProductType.Cloth)
            return true;

        return !string.IsNullOrWhiteSpace(Type) &&
               Prefab != null &&
               Prefab.GetComponentInChildren<DollItemView>(true) != null;
    }
}

[CreateAssetMenu(fileName = "ShopCatalog", menuName = "Doll Game/Shop Catalog")]
public class ShopCatalog : ScriptableObject
{
    [SerializeField]
    List<ShopSetUp.ClothInfo> clothInfos =
        new List<ShopSetUp.ClothInfo>();

    [SerializeField]
    List<ShopSetUp.PatternInfo> patternInfos =
        new List<ShopSetUp.PatternInfo>();

    [SerializeField]
    List<ShopSetUp.ClothesInfo> clothesInfos =
        new List<ShopSetUp.ClothesInfo>();

    public IReadOnlyList<ShopSetUp.ClothInfo> ClothInfos => clothInfos;
    public IReadOnlyList<ShopSetUp.PatternInfo> PatternInfos => patternInfos;
    public IReadOnlyList<ShopSetUp.ClothesInfo> ClothesInfos => clothesInfos;

    public bool TryGetItem(string itemId, out ShopProductData result)
    {
        result = null;

        if (string.IsNullOrWhiteSpace(itemId))
            return false;

        foreach (ShopSetUp.ClothInfo info in clothInfos)
        {
            if (info == null || info.itemId != itemId)
                continue;

            if (result != null)
                return false;

            result = new ShopProductData(info);
        }

        foreach (ShopSetUp.PatternInfo info in patternInfos)
        {
            if (info == null || info.itemId != itemId)
                continue;

            if (result != null)
                return false;

            result = new ShopProductData(info);
        }

        foreach (ShopSetUp.ClothesInfo info in clothesInfos)
        {
            if (info == null || info.itemId != itemId)
                continue;

            if (result != null)
                return false;

            result = new ShopProductData(info);
        }

        return result != null;
    }

    public bool TryValidateIds()
    {
        if (clothInfos == null || patternInfos == null || clothesInfos == null)
            return false;

        HashSet<string> ids = new HashSet<string>();

        foreach (ShopSetUp.ClothInfo info in clothInfos)
        {
            if (info == null || !TryAddId(info.itemId, ids))
                return false;
        }

        foreach (ShopSetUp.PatternInfo info in patternInfos)
        {
            if (info == null || !TryAddId(info.itemId, ids))
                return false;
        }

        foreach (ShopSetUp.ClothesInfo info in clothesInfos)
        {
            if (info == null || !TryAddId(info.itemId, ids))
                return false;
        }

        return true;
    }

    public bool TryValidateIds(out string unused)
    {
        unused = null;
        return TryValidateIds();
    }

    static bool TryAddId(string itemId, HashSet<string> ids)
    {
        return !string.IsNullOrWhiteSpace(itemId) && ids.Add(itemId);
    }
}
