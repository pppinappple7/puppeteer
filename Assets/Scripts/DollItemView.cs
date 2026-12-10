
using UnityEngine;

public class DollItemView : MonoBehaviour
{
    [SerializeField] private Renderer[] mainColorRenderers;
    [SerializeField] private Renderer[] accentColorRenderers;

    private MaterialPropertyBlock propertyBlock;
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    private void Awake()
    {
        propertyBlock = new MaterialPropertyBlock();
    }

    public void SetColors(Color main, Color accent)
    {
        SetColor(mainColorRenderers, main);
        SetColor(accentColorRenderers, accent);
    }

    public void SetMainColor(Color color)
    {
        SetColor(mainColorRenderers, color);
    }

    public void SetAccentColor(Color color)
    {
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

            for (int i = 0; i < target.sharedMaterials.Length; i++)
            {
                Material material = target.sharedMaterials[i];

                if (material == null || !material.HasProperty(BaseColor))
                    continue;

                target.GetPropertyBlock(propertyBlock, i);
                propertyBlock.SetColor(BaseColor, color);
                target.SetPropertyBlock(propertyBlock, i);
            }
        }
    }
}
