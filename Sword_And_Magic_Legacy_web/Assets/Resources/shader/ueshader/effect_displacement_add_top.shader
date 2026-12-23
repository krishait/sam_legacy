Shader "UE/Effect/Effect_displacement_add_Top" {
	Properties {
		_TintColor ("Tint Color", Vector) = (0.5,0.5,0.5,0.5)
		_MainTex ("Main Texture", 2D) = "white" {}
		_NoiseTex ("Distort Texture (RG)", 2D) = "white" {}
		_HeatTime ("Heat Time", Float) = 0
		_ForceX ("Strength X", Range(0, 1)) = 0.1
		_ForceY ("Strength Y", Range(0, 1)) = 0.1
	}
	SubShader {
		Tags { "Queue"="Transparent+100" "IgnoreProjector"="True" "RenderType"="Transparent" }
		LOD 200
		Blend SrcAlpha One
		Cull Off
		ZWrite Off
		ZTest Always
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _NoiseTex;
			float4 _NoiseTex_ST;
			fixed4 _TintColor;
			float _HeatTime;
			float _ForceX;
			float _ForceY;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
				fixed4 color : COLOR;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uvMain : TEXCOORD0;
				float2 uvNoise : TEXCOORD1;
				fixed4 color : COLOR;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uvMain = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.uvNoise = TRANSFORM_TEX(v.texcoord, _NoiseTex) + float2(_HeatTime, _HeatTime) * _Time.x;
				o.color = v.color;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 noise = tex2D(_NoiseTex, i.uvNoise);
				float2 offset = (noise.rg * 2.0 - 1.0) * float2(_ForceX, _ForceY);
				fixed4 col = tex2D(_MainTex, i.uvMain + offset) * _TintColor * i.color * 2.0;
				return col;
			}
			ENDCG
		}
	}
	Fallback "Mobile/Particles/Additive"
}
