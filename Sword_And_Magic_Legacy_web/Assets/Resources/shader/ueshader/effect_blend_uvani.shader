Shader "UE/Effect/Effect_blend_uvAni" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_tintColor ("Tint Color", Color) = (0.5,0.5,0.5,1)
		_ScrollX ("Scroll X", Float) = 0.5
		_ScrollY ("Scroll Y", Float) = 0.5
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
			fixed4 _tintColor;
			float _ScrollX;
			float _ScrollY;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
				fixed4 color : COLOR;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				fixed4 color : COLOR;
				
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.uv += float2(_ScrollX, _ScrollY) * _Time.y;
				o.color = v.color;
				
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 col = tex2D(_MainTex, i.uv) * _tintColor * i.color * 2.0;
				
				
				return col;
			}
			ENDCG
		}
	}
	Fallback "Mobile/Particles/Alpha Blended"
}
