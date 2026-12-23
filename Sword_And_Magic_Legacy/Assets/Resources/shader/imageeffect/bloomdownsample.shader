Shader "Hidden/Bloom Downsample" {
	Properties {
		_MainTex ("Screen Blended", 2D) = "" {}
		_ColorBuffer ("Color", 2D) = "" {}
	}
	SubShader {
		ZTest Always Cull Off ZWrite Off 
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			sampler2D _ColorBuffer;
			fixed4 frag (v2f_img i) : SV_Target {
				fixed4 c1 = tex2D(_MainTex, i.uv);
				fixed4 c2 = tex2D(_ColorBuffer, i.uv);
				return c1 + c2;
			}
			ENDCG
		}
}

	Fallback Off
}

