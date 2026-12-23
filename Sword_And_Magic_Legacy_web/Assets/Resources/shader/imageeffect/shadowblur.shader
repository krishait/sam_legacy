Shader "Hidden/RTShadow" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_Bloom ("Bloom (RGB)", 2D) = "black" {}
	}
	SubShader {
		ZTest Always Cull Off ZWrite Off 
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			sampler2D _Bloom;
			fixed4 frag (v2f_img i) : SV_Target {
				fixed4 baseCol = tex2D(_MainTex, i.uv);
				fixed4 bloomCol = tex2D(_Bloom, i.uv);
				return baseCol * bloomCol;
			}
			ENDCG
		}
}

	Fallback Off
}

