// Claude: blend/cull/cutout from the original Sword&Magic GLES shader (21001_220_346 shader.bundle):
// opaque, ZWrite On, Cull Back, cut where the mask <= 0.1. Cull Back stops the inner side of
// long cloaks from being drawn over the outer side. Color = tex * 0.3 (darkened), as in the original.
Shader "Hidden/UE/Program/Dialog gray_Android" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
	}
	SubShader {
		Tags { "Queue"="Geometry" "IgnoreProjector"="True" "RenderType"="Opaque" }
		LOD 200
		Pass {
			Tags { "Queue"="Geometry" "IgnoreProjector"="True" "RenderType"="Opaque" }
			ZWrite On
			Cull Back

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _AlphaTex;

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
				fixed4 col = tex2D(_MainTex, i.uv);
				if (tex2D(_AlphaTex, i.uv).r <= 0.1) discard;
				return fixed4(col.rgb * 0.3, 0.0);
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
