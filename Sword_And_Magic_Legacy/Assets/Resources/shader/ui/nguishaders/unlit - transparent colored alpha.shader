Shader "Unlit/Transparent Colored Alpha" {
	Properties {
		_MainTex ("Base (RGB), Alpha (A)", 2D) = "white" {}
		_AlphaTex ("Alpha", 2D) = "black" {}
	}

	SubShader {
		LOD 100

		Tags {
			"Queue" = "Transparent"
			"IgnoreProjector" = "True"
			"RenderType" = "Transparent"
		}

		Cull Off
		ZWrite Off
		Offset -1, -1
		Blend SrcAlpha OneMinusSrcAlpha

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			#include "NGUI_UIHelper.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _AlphaTex;

			struct appdata_t {
				float4 vertex : POSITION;
				fixed4 color : COLOR;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 vertex : SV_POSITION;
				fixed4 color : COLOR;
				float2 texcoord : TEXCOORD0;

			};

			v2f vert (appdata_t v) {
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.color = v.color;
				o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);

				return o;
			}

			fixed4 frag (v2f i) : SV_Target {
				fixed4 col;
				col.rgb = tex2D(_MainTex, i.texcoord).rgb;
				fixed4 alphaTex = tex2D(_AlphaTex, i.texcoord);
				col.a = max(alphaTex.a, alphaTex.r);
				return ApplyUIColor(col, i.color);
			}
			ENDCG
		}
	}


	Fallback "Unlit/Transparent"
}
