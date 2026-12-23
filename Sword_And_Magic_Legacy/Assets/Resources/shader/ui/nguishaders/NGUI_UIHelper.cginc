#ifndef NGUI_UI_HELPER_INCLUDED
#define NGUI_UI_HELPER_INCLUDED

#include "UnityCG.cginc"

// Evaluates whether vertex color is a special NGUI state sentinel:
// msHighlightColor: Color32(1, 1, 1, a) => r,g,b ~ 1/255 (0.00392 in Gamma, 0.000005 in Linear)
// msGrayColor:      Color32(2, 2, 2, a) => r,g,b ~ 2/255 (0.00784 in Gamma, 0.000022 in Linear)
inline fixed4 ApplyUIColor(fixed4 texCol, fixed4 vertexCol)
{
    bool isMonochrome = (abs(vertexCol.r - vertexCol.g) < 0.002) && (abs(vertexCol.g - vertexCol.b) < 0.002);

    // Highlight state (button pressed down): brighten texture slightly
    if (isMonochrome && ((vertexCol.r > 0.0015 && vertexCol.r < 0.0055) || (vertexCol.r > 0.000001 && vertexCol.r < 0.00001)))
    {
        texCol.rgb = texCol.rgb * 1.25 + fixed3(0.08, 0.08, 0.08);
        texCol.a *= vertexCol.a;
        return texCol;
    }
    // Grayscale state (inactive / disabled widget): convert to grayscale
    else if (isMonochrome && ((vertexCol.r >= 0.0055 && vertexCol.r < 0.011) || (vertexCol.r >= 0.00001 && vertexCol.r < 0.00005)))
    {
        fixed gray = Luminance(texCol.rgb);
        texCol.rgb = fixed3(gray, gray, gray);
        texCol.a *= vertexCol.a;
        return texCol;
    }

    // Normal tint
    return texCol * vertexCol;
}

// Premultiplied alpha variant
inline fixed4 ApplyUIColorPMA(fixed4 texCol, fixed4 vertexCol)
{
    bool isMonochrome = (abs(vertexCol.r - vertexCol.g) < 0.002) && (abs(vertexCol.g - vertexCol.b) < 0.002);

    // Highlight state
    if (isMonochrome && ((vertexCol.r > 0.0015 && vertexCol.r < 0.0055) || (vertexCol.r > 0.000001 && vertexCol.r < 0.00001)))
    {
        texCol.rgb = (texCol.rgb * 1.25 + fixed3(0.08, 0.08, 0.08) * texCol.a) * vertexCol.a;
        texCol.a *= vertexCol.a;
        return texCol;
    }
    // Grayscale state
    else if (isMonochrome && ((vertexCol.r >= 0.0055 && vertexCol.r < 0.011) || (vertexCol.r >= 0.00001 && vertexCol.r < 0.00005)))
    {
        fixed gray = Luminance(texCol.rgb);
        texCol.rgb = fixed3(gray, gray, gray) * vertexCol.a;
        texCol.a *= vertexCol.a;
        return texCol;
    }

    // Normal PMA tint
    return texCol * vertexCol;
}

// Text variant
inline fixed4 ApplyUITextColor(fixed4 vertexCol, fixed texAlpha)
{
    bool isMonochrome = (abs(vertexCol.r - vertexCol.g) < 0.002) && (abs(vertexCol.g - vertexCol.b) < 0.002);

    // Highlight state
    if (isMonochrome && ((vertexCol.r > 0.0015 && vertexCol.r < 0.0055) || (vertexCol.r > 0.000001 && vertexCol.r < 0.00001)))
    {
        fixed4 col;
        col.rgb = fixed3(1.0, 1.0, 1.0);
        col.a = vertexCol.a * texAlpha;
        return col;
    }
    // Grayscale state
    else if (isMonochrome && ((vertexCol.r >= 0.0055 && vertexCol.r < 0.011) || (vertexCol.r >= 0.00001 && vertexCol.r < 0.00005)))
    {
        fixed4 col;
        col.rgb = fixed3(0.55, 0.55, 0.55);
        col.a = vertexCol.a * texAlpha;
        return col;
    }

    fixed4 col = vertexCol;
    col.a *= texAlpha;
    return col;
}

#endif
