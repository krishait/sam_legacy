// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
Shader "Hidden/UE/Character/Monster_Android" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_flash ("flash factor", Range(0, 1)) = 0
		_flashColor ("flash Color", Color) = (0.5,0.5,0.5,1)
	}
	SubShader {
		Tags { "Queue"="Geometry" "IgnoreProjector"="True" "RenderType"="Opaque" }
		LOD 200
		Pass {
			Tags { "Queue"="Geometry" "IgnoreProjector"="True" "RenderType"="Opaque" }
			Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			sampler2D _AlphaTex;
			float _flash;
			float4 _flashColor;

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
				float4 pos = v.vertex;
				o.pos = UnityObjectToClipPos(float4(pos.xyz, 1.0));
				o.uv = v.texcoord;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 mainTex = tex2D(_MainTex, i.uv);
				// original always cuts the texture by its mask (no _Cutoff switch)
				if (tex2D(_AlphaTex, i.uv).r <= 0.1) discard;
				return fixed4(mainTex.rgb + _flashColor.rgb * _flash, 0.0);
			}
			ENDCG
		}
	}
	Fallback Off
}
