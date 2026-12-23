Shader "UE/Effect/Effect_tint_3Texture_culloff" {
	Properties {
		_MainColor ("Main Color", Vector) = (0.5,0.5,0.5,1)
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AddColor ("Add Color", Vector) = (0.5,0.5,0.5,1)
		_AddTex ("Add Tex(RGB)", 2D) = "white" {}
		_BlendColor ("Blend Color", Vector) = (0.5,0.5,0.5,1)
		_BlendTex ("Blend Tex(RGB)", 2D) = "white" {}
		_cullOff ("cull off", Float) = 0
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
			sampler2D _AddTex;
			float4 _AddTex_ST;
			sampler2D _BlendTex;
			float4 _BlendTex_ST;
			fixed4 _MainColor, _AddColor, _BlendColor;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv1 : TEXCOORD0;
				float2 uv2 : TEXCOORD1;
				float2 uv3 : TEXCOORD2;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv1 = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.uv2 = TRANSFORM_TEX(v.texcoord, _AddTex);
				o.uv3 = TRANSFORM_TEX(v.texcoord, _BlendTex);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 c1 = tex2D(_MainTex, i.uv1) * _MainColor;
				fixed4 c2 = tex2D(_AddTex, i.uv2) * _AddColor;
				fixed4 c3 = tex2D(_BlendTex, i.uv3) * _BlendColor;
				return c1 + c2 + c3;
			}
			ENDCG
		}
	}
	Fallback "Mobile/Particles/Additive"
}
