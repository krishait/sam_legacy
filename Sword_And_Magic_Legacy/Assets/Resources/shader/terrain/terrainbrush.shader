Shader "Projector/TerrainBrash" {
	Properties {
		_Color ("Main Color", Vector) = (0.2,0,0.2,1)
		_ShadowTex ("Cookie", 2D) = "" {}
	}
	SubShader {
		Tags { "Queue"="Transparent" }
		Pass {
			ZWrite Off
			Blend SrcAlpha OneMinusSrcAlpha
			Offset -1, -1

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			float4x4 unity_Projector;
			sampler2D _ShadowTex;
			fixed4 _Color;

			struct v2f {
				float4 uvShadow : TEXCOORD0;
				float4 pos : SV_POSITION;
			};

			v2f vert (float4 vertex : POSITION) {
				v2f o;
				o.pos = UnityObjectToClipPos(vertex);
				o.uvShadow = mul(unity_Projector, vertex);
				return o;
			}

			fixed4 frag (v2f i) : SV_Target {
				fixed4 texS = tex2Dproj(_ShadowTex, UNITY_PROJ_COORD(i.uvShadow));
				return texS * _Color;
			}
			ENDCG
		}
	}

	Fallback "Unlit/Transparent"
}
