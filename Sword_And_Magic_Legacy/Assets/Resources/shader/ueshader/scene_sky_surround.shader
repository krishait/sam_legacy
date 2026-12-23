Shader "UE/Scene/Sky_Surround" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_ChangeTex ("Change (RGB)", 2D) = "white" {}
		_blendFactor ("Blend Factor", Range(0, 1)) = 0
		_Color ("Main Color", Color) = (1,1,1,1)
	}
	SubShader {
		Tags { "Queue"="Background+1" "RenderType"="Background" "PreviewType"="Skybox" }
		Cull Off
		ZWrite Off
		Blend SrcAlpha OneMinusSrcAlpha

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
			fixed4 _Color;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
				fixed4 color : COLOR;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv1 : TEXCOORD0;
				float2 uv2 : TEXCOORD1;
				fixed4 color : COLOR;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv1 = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.uv2 = TRANSFORM_TEX(v.texcoord, _ChangeTex);
				o.color = v.color;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 c1 = tex2D(_MainTex, i.uv1);
				fixed4 c2 = tex2D(_ChangeTex, i.uv2);
				fixed4 col = lerp(c1, c2, _blendFactor) * _Color;
				col.a *= i.color.a;
				return col;
			}
			ENDCG
		}
	}
	Fallback "Unlit/Transparent"
}
