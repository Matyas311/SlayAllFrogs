using System.Collections.Generic;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [SerializeField] Material flashMaterial;
    [SerializeField] float duration = 0.08f;
    [SerializeField] Gradient damageColor = new Gradient();

    private Renderer[] renderers;
    private Material[][] originals;
    private MaterialPropertyBlock propBlock;
    private float maxReferenceDamage;
    private float timeLeft;
    private int colorPropertyId;
    private bool hasColorProperty;
    private Material overrideMaterial;
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    void Awake()
    {
        propBlock = new MaterialPropertyBlock();

        if (flashMaterial != null)
        {
            if (flashMaterial.HasProperty(BaseColorId))
            {
                colorPropertyId = BaseColorId;
                hasColorProperty = true;
            }
            else if (flashMaterial.HasProperty(ColorId))
            {
                colorPropertyId = ColorId;
                hasColorProperty = true;
            }
        }

        var list = new List<Renderer>();
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            if (r is MeshRenderer || r is SkinnedMeshRenderer)
                list.Add(r);

        renderers = list.ToArray();
        originals = new Material[renderers.Length][];
        for (int i = 0; i < renderers.Length; i++)
            originals[i] = renderers[i].sharedMaterials;
    }

    public void Flash(float damage, float maxHP)
    {
        if (flashMaterial == null || renderers.Length == 0) return;

        float referenceDamage = maxHP > 0f ? maxHP : maxReferenceDamage;
        float t = maxHP > 0f ? Mathf.Clamp01(damage / maxHP) : 1f;
        t = Mathf.Lerp(0.3f, 1f, t);
        Color targetColor = damageColor.Evaluate(t);

        for (int i = 0; i < renderers.Length; i++)
        {
            if (timeLeft <= 0f)
            {
                var mats = new Material[originals[i].Length];
                for (int m = 0; m < mats.Length; m++)
                    mats[m] = flashMaterial;
                renderers[i].sharedMaterials = mats;
            }

            if (hasColorProperty)
            {
                renderers[i].GetPropertyBlock(propBlock);
                propBlock.SetColor(colorPropertyId, targetColor);
                renderers[i].SetPropertyBlock(propBlock);
            }
        }

        timeLeft = duration;
    }


    void Update()
    {
        if (timeLeft <= 0f) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            RestoreMaterials();
        }
    }

    public void SetOverrideMaterial(Material mat)
    {
        overrideMaterial = mat;
        if (timeLeft <= 0f)
            RestoreMaterials();
    }

    void RestoreMaterials()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (hasColorProperty)
            {
                renderers[i].GetPropertyBlock(propBlock);
                propBlock.Clear();
                renderers[i].SetPropertyBlock(propBlock);
            }

            if (overrideMaterial != null)
            {
                var mats = new Material[originals[i].Length];
                for (int m = 0; m < mats.Length; m++)
                    mats[m] = overrideMaterial;
                renderers[i].sharedMaterials = mats;
            }
            else
            {
                renderers[i].sharedMaterials = originals[i];
            }
        }
    }



}