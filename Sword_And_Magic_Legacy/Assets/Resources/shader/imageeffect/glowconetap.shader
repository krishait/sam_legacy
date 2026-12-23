Shader "Hidden/GlowConeTap" {
	Properties {
		_Color ("Color", Vector) = (1,1,1,0)
		_MainTex ("", 2D) = "white" {}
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
			fixed4 _Color;
			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv[4] : TEXCOORD0;
			};
			v2f vert(appdata_img v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				float2 off = _MainTex_TexelSize.xy * 1.5;
				o.uv[0] = v.texcoord + float2(-off.x, -off.y);
				o.uv[1] = v.texcoord + float2( off.x, -off.y);
				o.uv[2] = v.texcoord + float2(-off.x,  off.y);
				o.uv[3] = v.texcoord + float2( off.x,  off.y);
				return o;
			}
			fixed4 frag(v2f i) : SV_Target {
				fixed4 c = tex2D(_MainTex, i.uv[0]);
				c += tex2D(_MainTex, i.uv[1]);
				c += tex2D(_MainTex, i.uv[2]);
				c += tex2D(_MainTex, i.uv[3]);
				return c * 0.25 * _Color;
			}
			ENDCG
		}
}

	Fallback Off
}

