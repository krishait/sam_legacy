// Claude 2026-11-04: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle):
// base texture blended to the scrolling 2nd layer by base alpha, then lit by the lightmap (2 * lm).
Shader "UE/Scene/After lightMap/Lava" {
	Properties {
		_MainTex ("Base layer (RGB)", 2D) = "black" {}
		_DetailTex ("2nd layer (RGB)", 2D) = "white" {}
		_ScrollX ("Base layer Scroll speed X", Float) = 1
		_ScrollY ("Base layer Scroll speed Y", Float) = 0
		_AMultiplier ("Layer Multiplier", Float) = 0.5
		_cullOff ("cull off", Range(0, 1)) = 0
	}
	SubShader {
		Tags { "Queue"="Geometry" "RenderType"="Opaque" }
		LOD 200
		Pass {
			Cull Back
			ColorMask RGB
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			#include "UELightmapDecode.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _DetailTex;
			float _ScrollX, _ScrollY, _AMultiplier, _cullOff;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
				float2 texcoord1 : TEXCOORD1;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float2 uv2 : TEXCOORD1;
				float2 lmap : TEXCOORD2;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				// original: uv + frac((ScrollX, ScrollY) * _Time.xy)
				o.uv2 = o.uv + frac(float2(_ScrollX, _ScrollY) * _Time.xy);
				o.lmap = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 b = tex2D(_MainTex, i.uv);
				if (b.a < _cullOff) discard;
				half4 o = lerp(b, tex2D(_DetailTex, i.uv2) * _AMultiplier, b.aaaa);
				o.rgb *= UEDecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, i.lmap));
				return o;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
