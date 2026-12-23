Shader "Hidden/Unlit/Transparent Colored Alpha 1" {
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
			float4 _ClipRange0 = float4(0.0, 0.0, 1.0, 1.0);
			float4 _ClipArgs0 = float4(1000.0, 1000.0, 0.0, 1.0);
			struct appdata_t {
				float4 vertex : POSITION;
				fixed4 color : COLOR;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 vertex : SV_POSITION;
				fixed4 color : COLOR;
				float2 texcoord : TEXCOORD0;
				float2 worldPos : TEXCOORD1;
			};

			v2f vert (appdata_t v) {
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.color = v.color;
				o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.worldPos = v.vertex.xy * _ClipRange0.zw + _ClipRange0.xy;
				return o;
			}

			fixed4 frag (v2f i) : SV_Target {
				fixed4 col;
				col.rgb = tex2D(_MainTex, i.texcoord).rgb;
				fixed4 alphaTex = tex2D(_AlphaTex, i.texcoord);
				col.a = max(alphaTex.a, alphaTex.r);
				col = ApplyUIColor(col, i.color);
				float2 pos = float2(i.worldPos.x * _ClipArgs0.w - i.worldPos.y * _ClipArgs0.z, i.worldPos.x * _ClipArgs0.z + i.worldPos.y * _ClipArgs0.w);
				float2 factor = (float2(1.0, 1.0) - abs(pos)) * _ClipArgs0.xy;
				col.a *= clamp(min(factor.x, factor.y), 0.0, 1.0);
				return col;
			}
			ENDCG
		}
	}
	Fallback "Unlit/Transparent"
}
