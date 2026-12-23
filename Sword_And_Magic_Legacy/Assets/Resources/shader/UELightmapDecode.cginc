#ifndef UE_LIGHTMAP_DECODE_INCLUDED
#define UE_LIGHTMAP_DECODE_INCLUDED

#include "UnityCG.cginc"

// Claude 2026-11-04 (v2). Returns the value stored in the source lightmap PNG (0..1).
// The PNGs are imported with sRGB on, and Unity 6 encodes them so that the LINEAR-space decode gives the PNG value:
// png == pow(5 * a * rgb, 2.2) for RGBM (checked pixel by pixel on the J1 Android bundle: ratio 1.01, p10-p90 0.99..1.04).
// This project renders in gamma space, where the stock gamma decode (5 * a * rgb) gives pow(png, 1/2.2):
// shadows lifted and contrast flattened. So decode explicitly and undo the gamma.
inline half3 UEDecodeLightmapRaw(half4 color)
{
#if defined(UNITY_LIGHTMAP_DLDR_ENCODING)
    return pow(2.0 * color.rgb, 2.2);
#else
    // RGBM (Android/Standalone "Normal Quality"). On Unity 6 Windows standalone the keyword is FULL_HDR
    // but the texture still holds this RGBM data, so the same decode is used there.
    return pow((5.0 * color.a) * color.rgb, 2.2);
#endif
}

// The original Unity 5 mobile shaders light every scene with lm = 2.0 * lightmap texel
// (21001 shader.bundle: normal scn obj, leaf, cubemap, Jinbi, grass, terrain 4Textures, snow, lava, FLAG, crystal).
inline half3 UEDecodeLightmap(half4 color)
{
    return 2.0 * UEDecodeLightmapRaw(color);
}

#endif
