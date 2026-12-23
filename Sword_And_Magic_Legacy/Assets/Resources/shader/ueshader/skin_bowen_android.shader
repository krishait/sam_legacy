Shader "Hidden/UE/Character/bowen_Android" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
		_ChannelMap ("Chanelmap", 2D) = "black" {}
		_ReflectMap ("Reflectmap", 2D) = "white" {}
		_addMap ("Add Map", 2D) = "black" {}
		_speedX ("Speed X", Float) = 0.5
		_speedY ("Speed Y", Float) = 0.5
		_addFactor ("Add Factor", Range(0, 2)) = 1
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 200
		Cull Off

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _ChannelMap;
			sampler2D _ReflectMap;
			sampler2D _addMap;
			float4 _addMap_ST;
			sampler2D _AlphaTex;
			float _Cutoff;
			float _speedX, _speedY, _addFactor;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float2 uvAdd : TEXCOORD1;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.uvAdd = TRANSFORM_TEX(v.texcoord, _addMap) + float2(_speedX, _speedY) * _Time.y;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 col = tex2D(_MainTex, i.uv);
				fixed alpha = min(col.a, tex2D(_AlphaTex, i.uv).r);
				fixed cutoff = _Cutoff > 0.01 ? _Cutoff : 0.5;
				clip(alpha - cutoff);

				fixed4 ch = tex2D(_ChannelMap, i.uv);
				fixed4 refl = tex2D(_ReflectMap, i.uv);
				fixed4 add = tex2D(_addMap, i.uvAdd);

				col.rgb += refl.rgb * ch.g + add.rgb * _addFactor;
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
