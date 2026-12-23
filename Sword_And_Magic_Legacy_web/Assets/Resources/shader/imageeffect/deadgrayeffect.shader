Shader "Hidden/DeadGrayEffect" {
	Properties {
		_MainTex ("Base", 2D) = "white" {}
		_GrayFactor ("Gray Factor", Range(0, 1)) = 0
	}
	SubShader {
		ZTest Always Cull Off ZWrite Off 
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			fixed _GrayFactor;
			fixed4 frag (v2f_img i) : SV_Target {
				fixed4 col = tex2D(_MainTex, i.uv);
				fixed g = Luminance(col.rgb);
				col.rgb = lerp(col.rgb, fixed3(g, g, g), _GrayFactor);
				return col;
			}
			ENDCG
		}
}

	Fallback Off
}

