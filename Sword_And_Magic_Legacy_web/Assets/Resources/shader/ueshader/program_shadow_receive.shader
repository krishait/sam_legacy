Shader "UE/Shadow_Receiver" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_ShadowStrength ("Shadow Strength", Range(0, 1)) = 0.45
	}
	SubShader {
		Tags { "Queue"="Transparent-100" "RenderType"="Transparent" }
		Pass {
			ZWrite Off
			Blend DstColor Zero
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_ST;
			fixed _ShadowStrength;
			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
			};
			v2f vert(float4 v : POSITION, float2 uv : TEXCOORD0) {
				v2f o;
				o.pos = UnityObjectToClipPos(v);
				o.uv = TRANSFORM_TEX(uv, _MainTex);
				return o;
			}
			fixed4 frag(v2f i) : SV_Target {
				fixed4 c = tex2D(_MainTex, i.uv);
				float shadow = saturate(c.r);
				fixed strength = _ShadowStrength > 0.01 ? _ShadowStrength : 0.45;
				float shadowFactor = lerp(1.0 - strength, 1.0, shadow);
				return fixed4(shadowFactor, shadowFactor, shadowFactor, 1.0);
			}
			ENDCG
		}
	}

	Fallback "Unlit/Transparent"
}

