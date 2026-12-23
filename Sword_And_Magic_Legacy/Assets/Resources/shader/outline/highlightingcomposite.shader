Shader "Hidden/Highlighted/Composite" {
	Properties {
		_MainTex ("", 2D) = "" {}
		_BlurTex ("", 2D) = "" {}
		_StencilTex ("", 2D) = "" {}
	}
	SubShader {
		ZTest Always Cull Off ZWrite Off 
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			sampler2D _BlurTex;
			sampler2D _StencilTex;
			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
			};
			v2f vert(appdata_img v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.texcoord;
				return o;
			}
			fixed4 frag(v2f i) : SV_Target {
				fixed4 scene = tex2D(_MainTex, i.uv);
				fixed4 glow = tex2D(_BlurTex, i.uv);
				fixed4 stencil = tex2D(_StencilTex, i.uv);
				fixed halo = saturate(glow.a - stencil.a);
				scene.rgb = lerp(scene.rgb, glow.rgb, halo);
				return scene;
			}
			ENDCG
		}
}

	Fallback Off
}

