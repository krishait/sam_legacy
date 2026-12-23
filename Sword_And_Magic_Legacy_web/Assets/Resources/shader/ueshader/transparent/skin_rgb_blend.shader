// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
// Additive (SrcAlpha One), ZWrite Off, Cull Back, ColorMask RGB; color = tex * 2 * _tintColor.
Shader "UE/Character/Skin_rgb_blend" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_tintColor ("Tint Color", Color) = (0.09,0.09,0.09,1)
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		LOD 200
		Pass {
			Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
			Blend SrcAlpha One
			ZWrite Off
			Cull Back
			ColorMask RGB

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			float4 _tintColor;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(float4(v.vertex.xyz, 1.0));
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				return tex2D(_MainTex, i.uv) * 2.0 * _tintColor;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
