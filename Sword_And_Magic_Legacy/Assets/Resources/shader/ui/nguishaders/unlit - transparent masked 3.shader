Shader "Hidden/Unlit/Transparent Masked 3" {
	Properties {
		_MainTex ("Base (RGB), Alpha (A)", 2D) = "white" {}
		_Mask ("Alpha (A)", 2D) = "white" {}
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
			sampler2D _Mask;
			float4 _ClipRange0 = float4(0.0, 0.0, 1.0, 1.0);
			float4 _ClipArgs0 = float4(1000.0, 1000.0, 0.0, 1.0);
			float4 _ClipRange1 = float4(0.0, 0.0, 1.0, 1.0);
			float4 _ClipArgs1 = float4(1000.0, 1000.0, 0.0, 1.0);
			float4 _ClipRange2 = float4(0.0, 0.0, 1.0, 1.0);
			float4 _ClipArgs2 = float4(1000.0, 1000.0, 0.0, 1.0);
			struct appdata_t {
				float4 vertex : POSITION;
				fixed4 color : COLOR;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 vertex : SV_POSITION;
				fixed4 color : COLOR;
				float2 texcoord : TEXCOORD0;
				float4 worldPos : TEXCOORD1;
				float2 worldPos2 : TEXCOORD2;
			};

			v2f vert (appdata_t v) {
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.color = v.color;
				o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.worldPos.xy = v.vertex.xy * _ClipRange0.zw + _ClipRange0.xy;
				o.worldPos.zw = v.vertex.xy * _ClipRange1.zw + _ClipRange1.xy;
				o.worldPos2 = v.vertex.xy * _ClipRange2.zw + _ClipRange2.xy;
				return o;
			}

			fixed4 frag (v2f i) : SV_Target {
				fixed4 col = ApplyUIColor(tex2D(_MainTex, i.texcoord), i.color); col.a *= tex2D(_Mask, i.texcoord).a;
				float2 pos0 = float2(i.worldPos.x * _ClipArgs0.w - i.worldPos.y * _ClipArgs0.z, i.worldPos.x * _ClipArgs0.z + i.worldPos.y * _ClipArgs0.w);
				float2 factor0 = (float2(1.0, 1.0) - abs(pos0)) * _ClipArgs0.xy;
				float f0 = clamp(min(factor0.x, factor0.y), 0.0, 1.0);

				float2 pos1 = float2(i.worldPos.z * _ClipArgs1.w - i.worldPos.w * _ClipArgs1.z, i.worldPos.z * _ClipArgs1.z + i.worldPos.w * _ClipArgs1.w);
				float2 factor1 = (float2(1.0, 1.0) - abs(pos1)) * _ClipArgs1.xy;
				float f1 = clamp(min(factor1.x, factor1.y), 0.0, 1.0);

				float2 pos2 = float2(i.worldPos2.x * _ClipArgs2.w - i.worldPos2.y * _ClipArgs2.z, i.worldPos2.x * _ClipArgs2.z + i.worldPos2.y * _ClipArgs2.w);
				float2 factor2 = (float2(1.0, 1.0) - abs(pos2)) * _ClipArgs2.xy;
				float f2 = clamp(min(factor2.x, factor2.y), 0.0, 1.0);

				col.a *= min(f0, min(f1, f2));
				return col;
			}
			ENDCG
		}
	}
	Fallback "Unlit/Transparent"
}
