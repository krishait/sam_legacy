Shader "UE/Scene/Scene_LightByHeight" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_DiffuseColor ("Diffuse Color", Vector) = (1,1,1,1)
		_WorldYRange ("World Y Range (min, max, unused, unused)", Vector) = (0, 10, 0, 0)
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 100

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			fixed4 _DiffuseColor;
			float4 _WorldYRange;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float heightFactor : TEXCOORD1;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.heightFactor = saturate((worldPos.y - _WorldYRange.x) / max(0.001, (_WorldYRange.y - _WorldYRange.x)));
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 col = tex2D(_MainTex, i.uv);
				col.rgb *= lerp(fixed3(0.5,0.5,0.5), _DiffuseColor.rgb, i.heightFactor);
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
