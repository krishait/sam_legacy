using System;
using UnityEngine;

[ExecuteAlways]
public class MapLightmapHolder : MonoBehaviour
{
    public Texture2D[] lightmaps;
    public Renderer[] renderers;
    public int[] lightmapIndices;
    public Vector4[] scaleOffsets;

    private void Awake()
    {
        Apply();
    }

    private void OnEnable()
    {
        Apply();
    }

    public void Apply()
    {
        if (lightmaps != null && lightmaps.Length > 0)
        {
            LightmapData[] data = new LightmapData[lightmaps.Length];
            for (int i = 0; i < lightmaps.Length; i++)
            {
                data[i] = new LightmapData { lightmapColor = lightmaps[i] };
            }
            LightmapSettings.lightmaps = data;
        }

        if (renderers != null && lightmapIndices != null && scaleOffsets != null)
        {
            int count = Mathf.Min(renderers.Length, Mathf.Min(lightmapIndices.Length, scaleOffsets.Length));
            for (int i = 0; i < count; i++)
            {
                var r = renderers[i];
                if (r != null)
                {
                    r.lightmapIndex = lightmapIndices[i];
                    r.lightmapScaleOffset = scaleOffsets[i];
                }
            }
        }
    }
}
