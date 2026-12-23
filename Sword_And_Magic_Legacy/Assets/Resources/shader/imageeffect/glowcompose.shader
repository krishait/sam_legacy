Shader "Hidden/GlowCompose" {
	Properties {
		_Color ("Glow Amount", Vector) = (1,1,1,1)
		_MainTex ("", 2D) = "white" {}
		_BlurTex ("", 2D) = "white" {}
	}
	SubShader {
		ZTest Always Cull Off ZWrite Off 
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			sampler2D _BlurTex;
			fixed4 _Color;
			fixed4 frag (v2f_img i) : SV_Target {
				fixed4 mainColor = tex2D(_MainTex, i.uv);
				fixed4 blurColor = tex2D(_BlurTex, i.uv);
				return mainColor + blurColor * _Color;
			}
			ENDCG
		}
}

	Fallback Off
}

