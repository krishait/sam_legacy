Shader "UE/Furniture/Plane" {
	Properties {
		_mark ("mark", 2D) = "White" {}
		_xCount ("xcount", Float) = 7
		_zCount ("zcount", Float) = 7
		_isLegal ("isLegal", Float) = 1
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		LOD 100
		Blend SrcAlpha OneMinusSrcAlpha
		Cull Off ZWrite Off

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _mark;
			float4 _mark_ST;
			float _xCount;
			float _zCount;
			float _isLegal;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.texcoord * float2(_xCount, _zCount);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 m = tex2D(_mark, i.uv);
				fixed4 col = (_isLegal >= 0.0) ? fixed4(0.2, 0.9, 0.2, 0.7) : fixed4(0.9, 0.2, 0.2, 0.7);
				return col * m;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
