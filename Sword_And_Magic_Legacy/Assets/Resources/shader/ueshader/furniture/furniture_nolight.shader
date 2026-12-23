Shader "UE/Furniture/NoLight" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "black" {}
		_ChannelMap ("Chanelmap", 2D) = "black" {}
		_ReflectMap ("Reflectmap", 2D) = "white" {}
		_AmbientColor ("_AmbientColor", Vector) = (0.8,0.8,0.8,0.8)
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
			sampler2D _ChannelMap;
			sampler2D _ReflectMap;
			fixed4 _AmbientColor;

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
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 mainCol = tex2D(_MainTex, i.uv);
				fixed4 ch = tex2D(_ChannelMap, i.uv);
				fixed4 refl = tex2D(_ReflectMap, i.uv);
				fixed3 finalColor = mainCol.rgb * _AmbientColor.rgb + refl.rgb * ch.g;
				return fixed4(finalColor, mainCol.a);
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
