Shader "Hidden/BlackFade" {
	Properties {
		_MainTex ("Base", 2D) = "white" {}
		_blackFactor ("Gray Factor", Range(0, 1)) = 0
	}
	SubShader {
		ZTest Always Cull Off ZWrite Off 
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			fixed _blackFactor;
			fixed4 frag (v2f_img i) : SV_Target {
				fixed4 col = tex2D(_MainTex, i.uv);
				col.rgb *= (1.0 - _blackFactor);
				return col;
			}
			ENDCG
		}
}

	Fallback Off
}

