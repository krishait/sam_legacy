// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
// Alpha blend, ZWrite On, Cull Back, ColorMask RGB; output alpha = _Factor (1 = opaque, 0 = invisible).
Shader "Hidden/UE/Character/Skin_rgb_fade_Android" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_Factor ("fade factor", Range(0, 1)) = 0
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		LOD 200
		Pass {
			Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite On
			Cull Back
			ColorMask RGB

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _AlphaTex;
			float _Factor;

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
				fixed4 c = tex2D(_MainTex, i.uv);
				if (tex2D(_AlphaTex, i.uv).r <= 0.1) discard;
				return fixed4(c.rgb, _Factor);
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
