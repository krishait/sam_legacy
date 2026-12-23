Shader "Hidden/Bloom Filter" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "" {}
	}
	SubShader {
		ZTest Always Cull Off ZWrite Off 
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _Threshhold;
			fixed4 frag (v2f_img i) : SV_Target {
				fixed4 c = tex2D(_MainTex, i.uv);
				c = max(0.0, c - _Threshhold);
				return c;
			}
			ENDCG
		}
}

	Fallback Off
}

