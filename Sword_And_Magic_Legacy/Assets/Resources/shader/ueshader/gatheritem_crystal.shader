Shader "UE/GatherItem/crystal" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_ChannelMap ("Chanelmap", 2D) = "black" {}
		_ReflectMap ("Reflectmap", 2D) = "white" {}
		_NormalMap ("NormalMap", 2D) = "bump" {}
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 200

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _ChannelMap;
			sampler2D _ReflectMap;
			sampler2D _NormalMap;

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 worldNormal : TEXCOORD2;
				float3 worldView : TEXCOORD1;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.worldView = _WorldSpaceCameraPos - worldPos;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 col = tex2D(_MainTex, i.uv);
				fixed4 ch = tex2D(_ChannelMap, i.uv);
				fixed4 refl = tex2D(_ReflectMap, i.uv);

				float3 n = normalize(i.worldNormal);
				float3 v = normalize(i.worldView);
				float rim = 1.0 - saturate(dot(v, n));

				fixed3 ambLight = max(UNITY_LIGHTMODEL_AMBIENT.rgb * 2.0, fixed3(0.5, 0.5, 0.5));
				col.rgb *= ambLight;
				col.rgb += refl.rgb * ch.g + pow(rim, 2.0) * ch.b;
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
