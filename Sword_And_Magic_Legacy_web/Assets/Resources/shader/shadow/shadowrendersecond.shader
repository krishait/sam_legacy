Shader "Hidden/ShadowCamSecond_Render" {
	Properties {
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		Pass {
			ZWrite On
			ZTest LEqual
			Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			float4x4 _ShadowProjectorMatrix;

			struct v2f {
				float4 pos : SV_POSITION;
				float2 depthAndY : TEXCOORD0;
			};

			v2f vert(appdata_base v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				float4 worldPos = mul(unity_ObjectToWorld, v.vertex);
				float4 projPos = mul(_ShadowProjectorMatrix, worldPos);
				o.depthAndY = float2(projPos.z, worldPos.y);
				return o;
			}

			float4 frag(v2f i) : SV_Target {
				return float4(0.0, i.depthAndY.x, i.depthAndY.y, 1.0);
			}
			ENDCG
		}
	}

	Fallback Off
}
