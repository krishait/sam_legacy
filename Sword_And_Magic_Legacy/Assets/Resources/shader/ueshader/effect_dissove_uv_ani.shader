Shader "UE/Effect/Effect_dissove_uv_ani" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_dissoveTex ("dissoveTex (RGB)", 2D) = "white" {}
		_tintColor ("Tint Color", Color) = (0.5,0.5,0.5,1)
		_ScrollX ("Base layer Scroll speed X", Float) = 0
		_ScrollY ("Base layer Scroll speed Y", Float) = 0
		_ScrollX2 ("dissove layer Scroll speed X", Float) = 0
		_ScrollY2 ("dissove layer Scroll speed Y", Float) = 0
		_dissoveFactor ("_dissoveFactor", Range(0, 1)) = 0
		_dissoveLineWidth ("dissoveLineWidth", Range(0, 0.5)) = 0.05
		_dissoveLineColor ("dissoveLineColor", Vector) = (1,1,1,1)
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		LOD 100
		Blend SrcAlpha One
		Cull Off
		ZWrite Off
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _dissoveTex;
			float4 _dissoveTex_ST;
			fixed4 _tintColor;
			float _ScrollX, _ScrollY, _ScrollX2, _ScrollY2;
			float _dissoveFactor;
			float _dissoveLineWidth;
			fixed4 _dissoveLineColor;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
				fixed4 color : COLOR;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float2 uvDis : TEXCOORD1;
				fixed4 color : COLOR;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex) + float2(_ScrollX, _ScrollY) * _Time.y;
				o.uvDis = TRANSFORM_TEX(v.texcoord, _dissoveTex) + float2(_ScrollX2, _ScrollY2) * _Time.y;
				o.color = v.color;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				half dis = tex2D(_dissoveTex, i.uvDis).r;
				clip(dis - _dissoveFactor);

				fixed4 col = tex2D(_MainTex, i.uv) * _tintColor * i.color * 2.0;
				half border = dis - _dissoveFactor;
				if (border < _dissoveLineWidth) {
					col.rgb += _dissoveLineColor.rgb;
				}
				return col;
			}
			ENDCG
		}
	}
	Fallback "Mobile/Particles/Additive"
}
