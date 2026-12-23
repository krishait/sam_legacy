Shader "Hidden/Highlighted/Blur" {
	Properties {
		_MainTex ("", 2D) = "" {}
		_Intensity ("", Range(0.25, 0.5)) = 0.3
	}
	SubShader {
		ZTest Always Cull Off ZWrite Off 
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			float _Intensity;
			float _OffsetScale;
			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv[4] : TEXCOORD0;
			};
			v2f vert(appdata_img v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				float2 offset = _MainTex_TexelSize.xy * _OffsetScale;
				o.uv[0] = v.texcoord + float2(-offset.x, -offset.y);
				o.uv[1] = v.texcoord + float2( offset.x, -offset.y);
				o.uv[2] = v.texcoord + float2(-offset.x,  offset.y);
				o.uv[3] = v.texcoord + float2( offset.x,  offset.y);
				return o;
			}
			fixed4 frag(v2f i) : SV_Target {
				fixed4 c = tex2D(_MainTex, i.uv[0]);
				c += tex2D(_MainTex, i.uv[1]);
				c += tex2D(_MainTex, i.uv[2]);
				c += tex2D(_MainTex, i.uv[3]);
				return c * (_Intensity * 0.25);
			}
			ENDCG
		}
}

	Fallback Off
}

