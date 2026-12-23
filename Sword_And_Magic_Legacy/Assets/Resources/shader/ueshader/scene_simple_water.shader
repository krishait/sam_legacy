Shader "UE/Scene/Scene_simple_water" {
	Properties {
		_MainTex ("Base layer (RGB)", 2D) = "white" {}
		_DetailTex ("2nd layer (RGB)", 2D) = "white" {}
		_ScrollX ("Base layer Scroll speed X", Float) = 0.1
		_ScrollY ("Base layer Scroll speed Y", Float) = 0
		_Scroll2X ("2nd layer Scroll speed X", Float) = 0
		_Scroll2Y ("2nd layer Scroll speed Y", Float) = 0.1
		_AMultiplier ("Layer Multiplier", Float) = 1.5
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		LOD 100
		Blend SrcAlpha OneMinusSrcAlpha
		Cull Off
		ZWrite Off

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _DetailTex;
			float4 _DetailTex_ST;
			float _ScrollX, _ScrollY, _Scroll2X, _Scroll2Y, _AMultiplier;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv1 : TEXCOORD0;
				float2 uv2 : TEXCOORD1;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv1 = TRANSFORM_TEX(v.texcoord, _MainTex) + float2(_ScrollX, _ScrollY) * _Time.y;
				o.uv2 = TRANSFORM_TEX(v.texcoord, _DetailTex) + float2(_Scroll2X, _Scroll2Y) * _Time.y;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 c1 = tex2D(_MainTex, i.uv1);
				fixed4 c2 = tex2D(_DetailTex, i.uv2);
				fixed4 col = (c1 * 0.5 + c2 * 0.5) * _AMultiplier;
				col.a = 0.7;
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
