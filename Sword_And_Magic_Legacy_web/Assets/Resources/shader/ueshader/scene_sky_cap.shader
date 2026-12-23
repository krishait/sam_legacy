Shader "UE/Scene/Sky_Cap" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_ScrollX ("Scroll X", Float) = 0.05
		_ScrollY ("Scroll Y", Float) = 0
		_ChangeTex ("Change (RGB)", 2D) = "white" {}
		_blendFactor ("Blend Factor", Range(0, 1)) = 0
		_Color ("Main Color", Color) = (1,1,1,1)
	}
	SubShader {
		Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
		Cull Off
		ZWrite Off

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _ChangeTex;
			float4 _ChangeTex_ST;
			float _blendFactor;
			float _ScrollX, _ScrollY;
			fixed4 _Color;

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
				o.uv1 = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.uv1 += float2(_ScrollX, _ScrollY) * _Time.y;
				o.uv2 = TRANSFORM_TEX(v.texcoord, _ChangeTex);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 c1 = tex2D(_MainTex, i.uv1);
				fixed4 c2 = tex2D(_ChangeTex, i.uv2);
				return lerp(c1, c2, _blendFactor) * _Color;
			}
			ENDCG
		}
	}
	Fallback "Unlit/Texture"
}
