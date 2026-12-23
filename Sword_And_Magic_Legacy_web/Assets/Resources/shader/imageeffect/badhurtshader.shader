Shader "Hidden/BadHurt" {
	Properties {
		_MainTex ("Base", 2D) = "white" {}
		_BloodTex ("Blood", 2D) = "clear" {}
	}
	SubShader {
		ZTest Always Cull Off ZWrite Off 
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			sampler2D _BloodTex;
			fixed4 frag (v2f_img i) : SV_Target {
				fixed4 screen = tex2D(_MainTex, i.uv);
				fixed4 blood = tex2D(_BloodTex, i.uv);
				screen.rgb = lerp(screen.rgb, screen.rgb * blood.rgb + blood.rgb, blood.a);
				return screen;
			}
			ENDCG
		}
}

	Fallback Off
}

