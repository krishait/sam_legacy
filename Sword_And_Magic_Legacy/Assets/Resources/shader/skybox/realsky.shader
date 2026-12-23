Shader "RealSky/RealSky" {
	Properties {
		_Texture01 ("Base (RGB)", 2D) = "white" {}
		_Texture02 ("Base (RGB)", 2D) = "white" {}
		_Blend ("Blend", Range(0, 1)) = 0
	}
	SubShader {
		Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
		Cull Off ZWrite Off
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _Texture01;
			sampler2D _Texture02;
			float4 _Texture01_ST;
			float _Blend;
			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
			};
			v2f vert(appdata_base v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _Texture01);
				return o;
			}
			fixed4 frag(v2f i) : SV_Target {
				fixed4 c1 = tex2D(_Texture01, i.uv);
				fixed4 c2 = tex2D(_Texture02, i.uv);
				return lerp(c1, c2, _Blend);
			}
			ENDCG
		}
	}
	Fallback "Unlit/Texture"
}
