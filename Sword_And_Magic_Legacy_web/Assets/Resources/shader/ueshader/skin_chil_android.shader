// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
// Opaque, ZWrite On, Cull Back. Ice color _ChillTex is mixed in by darkness: factor = 1 - (avg rgb)^2.
// _ChillTex comes from Texture&TexForShader&chill (UEMaterialChill).
Shader "Hidden/UE/Program/Chill_Android" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_ChillTex ("Chill (RGB)", 2D) = "white" {}
		_flash ("flash factor", Range(0, 1)) = 0
		_flashColor ("flash Color", Color) = (0.5,0.5,0.5,1)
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
			sampler2D _ChillTex;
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
				fixed4 chill = tex2D(_ChillTex, i.uv);
				fixed l = (col.r + col.g + col.b) * 0.33;
				float factor = 1.0 - l * l;
				return fixed4(lerp(col.rgb, chill.rgb, factor), 0.0);
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
