using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class PartPicker : MonoBehaviour
{
    [SerializeField] private UIShower uI;

    [FormerlySerializedAs("CombineSetUp")]
    [SerializeField] private CombineSetUp combineSetUp;

    [SerializeField] private string type;
    [SerializeField] private LayerMask layerMask;

    [Header("Evaluation")]
    [SerializeField]
    private Customer.Checkables partCheckable =
        Customer.Checkables.None;

    [SerializeField]
    private Customer.Checkables clothesCheckable =
        Customer.Checkables.None;

    [Header("Part")]
    [SerializeField] private Transform partContainer;
    [SerializeField] private Renderer[] defaultPartRenderers;

    [Header("Clothes")]
    [SerializeField] private Transform clothesContainer;
    [SerializeField] private GameObject clothes1;
    [SerializeField] private GameObject clothes2;
    [SerializeField] private Renderer[] defaultClothesRenderers;
    [SerializeField] private Pricer clothesPricer;

    public int price;

    private MeshRenderer meshRenderer;
    private MeshFilter meshFilter;
    private Outline outline;

    private bool[] originalPartStates;
    private bool[] originalClothesStates;

    private int originalPartPrice;
    private int originalClothesPrice;

    public string Type => type;

    public Customer.Checkables PartCheckable => partCheckable;
    public Customer.Checkables ClothesCheckable => clothesCheckable;

    public MeshRenderer MainRenderer => meshRenderer;
    public MeshFilter MainFilter => meshFilter;

    public GameObject ClothesObject1 => clothes1;
    public GameObject ClothesObject2 => clothes2;

    public Transform PartContainer => partContainer != null
        ? partContainer
        : transform;

    public Transform ClothesContainer => clothesContainer;

    public DollAssembly Assembly => GetComponentInParent<DollAssembly>();

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        meshFilter = GetComponent<MeshFilter>();
        outline = GetComponent<Outline>();

        if (partContainer == null)
            partContainer = transform;

        if (defaultPartRenderers == null || defaultPartRenderers.Length == 0)
            defaultPartRenderers = GetComponents<Renderer>();

        if (defaultClothesRenderers == null || defaultClothesRenderers.Length == 0)
            CollectDefaultClothesRenderers();

        if (clothesPricer == null && clothes1 != null &&
            clothes1.transform.parent != null)
        {
            clothesPricer = clothes1.transform.parent.GetComponent<Pricer>();
        }

        if (clothesPricer == null && clothesContainer != null)
            clothesPricer = clothesContainer.GetComponentInParent<Pricer>();

        CaptureOriginalVisuals();
    }

    private void Start()
    {
        CaptureOriginalVisuals();
    }

    private void CollectDefaultClothesRenderers()
    {
        List<Renderer> renderers = new List<Renderer>();

        AddRenderers(clothes1, renderers);
        AddRenderers(clothes2, renderers);

        defaultClothesRenderers = renderers.ToArray();
    }

    private void AddRenderers(GameObject target, List<Renderer> renderers)
    {
        if (target == null)
            return;

        Renderer[] found = target.GetComponentsInChildren<Renderer>(true);

        foreach (Renderer item in found)
        {
            if (item != null && !renderers.Contains(item))
                renderers.Add(item);
        }
    }

    private void Update()
    {
        if (uI != null && !uI.shown)
        {
            SetOutline(0f, Color.white);
            return;
        }

        if (combineSetUp == null || Camera.main == null)
            return;

        if (combineSetUp.ActiveSlot == this)
        {
            SetOutline(10f, Color.yellow);
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, layerMask) &&
            hit.collider.gameObject == gameObject)
        {
            SetOutline(5f, Color.white);

            if (Input.GetMouseButtonDown(0))
                combineSetUp.SelectSlot(this);
        }
        else
        {
            SetOutline(0f, Color.white);
        }
    }

    public bool CanInstall(Inventory sourceInventory, Inventory.combining item)
    {
        if (sourceInventory == null ||
            sourceInventory.Catalog == null ||
            item == null ||
            string.IsNullOrWhiteSpace(type))
            return false;

        if (!sourceInventory.Catalog.TryGetItem(
            item.itemId, out ShopProductData product))
            return false;

        if (!product.IsValid() || product.Type != type)
            return false;

        if (item is Inventory.Part)
        {
            return product.ProductType == ShopProductType.Pattern &&
                   PartContainer != null;
        }

        if (item is Inventory.Clothes)
        {
            return product.ProductType == ShopProductType.Clothes &&
                   clothesContainer != null;
        }

        return false;
    }

    public void CaptureOriginalVisuals()
    {
        if (originalPartStates == null)
            originalPartStates = CaptureStates(defaultPartRenderers);

        if (originalClothesStates == null)
            originalClothesStates = CaptureStates(defaultClothesRenderers);

        originalPartPrice = price;

        if (clothesPricer != null)
            originalClothesPrice = clothesPricer.price;
    }

    private bool[] CaptureStates(Renderer[] renderers)
    {
        if (renderers == null)
            return new bool[0];

        bool[] states = new bool[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
            states[i] = renderers[i] != null && renderers[i].enabled;

        return states;
    }

    public void SetDefaultPartVisible(bool visible)
    {
        SetRendererStates(defaultPartRenderers, originalPartStates, visible);
    }

    public void SetDefaultClothesVisible(bool visible)
    {
        SetRendererStates(defaultClothesRenderers, originalClothesStates, visible);
    }

    private void SetRendererStates(
        Renderer[] renderers,
        bool[] originalStates,
        bool visible)
    {
        if (renderers == null || originalStates == null)
            return;

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null)
                continue;

            renderers[i].enabled =
                visible && i < originalStates.Length && originalStates[i];
        }
    }

    public void SetPartPrice(int value)
    {
        price = value;
    }

    public void SetClothesPrice(int value)
    {
        if (clothesPricer != null)
            clothesPricer.price = value;
    }

    public void RestoreOriginalPartVisuals()
    {
        SetDefaultPartVisible(true);
        price = originalPartPrice;
    }

    public void RestoreOriginalClothesVisuals()
    {
        SetDefaultClothesVisible(true);

        if (clothesPricer != null)
            clothesPricer.price = originalClothesPrice;
    }

    public bool SharesClothesContainerWith(PartPicker other)
    {
        return other != null &&
               clothesContainer != null &&
               clothesContainer == other.clothesContainer;
    }

    private void SetOutline(float width, Color color)
    {
        if (outline == null)
            return;

        outline.OutlineWidth = width;
        outline.OutlineColor = color;
    }
}