// FXAA post effect for the main camera (used by SamFXAA.cs, loaded via Resources).
Shader "Hidden/SamFXAA"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
	}
	SubShader
	{
		Cull Off ZWrite Off ZTest Always
		Pass
		{
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_TexelSize;

			float Luma(float3 c)
			{
				return dot(c, float3(0.299, 0.587, 0.114));
			}

			fixed4 frag(v2f_img i) : SV_Target
			{
				float2 uv = i.uv;
				float2 px = _MainTex_TexelSize.xy;
				float4 texM = tex2D(_MainTex, uv);
				float3 rgbNW = tex2D(_MainTex, uv + float2(-1.0, -1.0) * px).rgb;
				float3 rgbNE = tex2D(_MainTex, uv + float2( 1.0, -1.0) * px).rgb;
				float3 rgbSW = tex2D(_MainTex, uv + float2(-1.0,  1.0) * px).rgb;
				float3 rgbSE = tex2D(_MainTex, uv + float2( 1.0,  1.0) * px).rgb;
				float lumaNW = Luma(rgbNW);
				float lumaNE = Luma(rgbNE);
				float lumaSW = Luma(rgbSW);
				float lumaSE = Luma(rgbSE);
				float lumaM = Luma(texM.rgb);
				float lumaMin = min(lumaM, min(min(lumaNW, lumaNE), min(lumaSW, lumaSE)));
				float lumaMax = max(lumaM, max(max(lumaNW, lumaNE), max(lumaSW, lumaSE)));

				float2 dir;
				dir.x = -((lumaNW + lumaNE) - (lumaSW + lumaSE));
				dir.y = ((lumaNW + lumaSW) - (lumaNE + lumaSE));
				float dirReduce = max((lumaNW + lumaNE + lumaSW + lumaSE) * (0.25 * (1.0 / 8.0)), 1.0 / 128.0);
				float rcpDirMin = 1.0 / (min(abs(dir.x), abs(dir.y)) + dirReduce);
				dir = clamp(dir * rcpDirMin, -8.0, 8.0) * px;

				float3 rgbA = 0.5 * (
					tex2D(_MainTex, uv + dir * (1.0 / 3.0 - 0.5)).rgb +
					tex2D(_MainTex, uv + dir * (2.0 / 3.0 - 0.5)).rgb);
				float3 rgbB = rgbA * 0.5 + 0.25 * (
					tex2D(_MainTex, uv + dir * -0.5).rgb +
					tex2D(_MainTex, uv + dir * 0.5).rgb);
				float lumaB = Luma(rgbB);
				float3 result = (lumaB < lumaMin || lumaB > lumaMax) ? rgbA : rgbB;
				return fixed4(result, texM.a);
			}
			ENDCG
		}
	}
	Fallback Off
}
