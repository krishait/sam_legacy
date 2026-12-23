Shader "Hidden/qte" {
	Properties {
		_MainTex ("Base", 2D) = "white" {}
		_ControlTex ("Control", 2D) = "black" {}
		_Intensity ("ssss", Float) = 0
	}
	SubShader {
		ZTest Always Cull Off ZWrite Off 
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			sampler2D _ControlTex;
			float4 _ControlTex_ST;
			float _Intensity;
			fixed4 frag (v2f_img i) : SV_Target {
				fixed4 mainCol = tex2D(_MainTex, i.uv);
				float2 ctrlUV = i.uv * _ControlTex_ST.xy + _ControlTex_ST.zw;
				fixed4 ctrlCol = tex2D(_ControlTex, ctrlUV);
				return lerp(mainCol, ctrlCol, saturate(_Intensity * ctrlCol.a));
			}
			ENDCG
		}
}

	Fallback Off
}

