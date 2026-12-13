using UnityEngine;

public class DollItemView : MonoBehaviour
{
    [SerializeField] private Renderer[] mainColorRenderers;
    [SerializeField] private Renderer[] accentColorRenderers;

    private MaterialPropertyBlock propertyBlock;

    private static readonly int BaseColor =
        Shader.PropertyToID("_BaseColor");

    public string ItemId { get; private set; }

    public Color MainColor { get; private set; }

    public Color AccentColor { get; private set; }

    private void Awake()
    {
        propertyBlock = new MaterialPropertyBlock();
    }

    public void Initialize(string itemId)
    {
        ItemId = itemId;
    }

    public void SetColors(Color main, Color accent)
    {
        MainColor = main;
        AccentColor = accent;

        SetColor(mainColorRenderers, main);
        SetColor(accentColorRenderers, accent);
    }

    public void SetMainColor(Color color)
    {
        MainColor = color;
        SetColor(mainColorRenderers, color);
    }

    public void SetAccentColor(Color color)
    {
        AccentColor = color;
        SetColor(accentColorRenderers, color);
    }

    private void SetColor(Renderer[] renderers, Color color)
    {
        if (renderers == null)
            return;

        foreach (Renderer target in renderers)
        {
            if (target == null)
                continue;

            Material[] materials = target.sharedMaterials;

            for (int i = 0; i < materials.Length; i++)
            {
                Material material = materials[i];

                if (material == null || !material.HasProperty(BaseColor))
                    continue;

                target.GetPropertyBlock(propertyBlock, i);
                propertyBlock.SetColor(BaseColor, color);
                target.SetPropertyBlock(propertyBlock, i);
            }
        }
    }
}