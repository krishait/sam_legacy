Shader "UE/Effect/Effect_2Texture_dissove_blend" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_tintColor ("Tint Color", Color) = (0.5,0.5,0.5,1)
		_dissoveTex ("Dissove Texture", 2D) = "white" {}
		_DissColor ("DissColor", Vector) = (1,1,1,1)
		_dissoveFactor ("DissoveFactor", Range(0, 1)) = 0
		_startFactor ("StartFactor", Range(0, 1)) = 0.1
		_ColorAnimate ("ColorAnimate", Range(0, 1)) = 0
		_Illuminate ("Illuminate", Range(0, 1)) = 1
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		LOD 100
		Blend SrcAlpha OneMinusSrcAlpha
		Cull Off
		ZWrite Off
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _dissoveTex;
			float4 _dissoveTex_ST;
			fixed4 _tintColor;
			fixed4 _DissColor;
			float _dissoveFactor;
			float _startFactor;
			float _ColorAnimate;
			float _Illuminate;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
				fixed4 color : COLOR;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float2 uvDissolve : TEXCOORD1;
				fixed4 color : COLOR;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.uvDissolve = TRANSFORM_TEX(v.texcoord, _dissoveTex);
				o.color = v.color;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				half dis = tex2D(_dissoveTex, i.uvDissolve).r;
				clip(dis - _dissoveFactor);

				fixed4 col = tex2D(_MainTex, i.uv) * _tintColor * i.color * 2.0;
				half border = dis - _dissoveFactor;
				if (border < _startFactor) {
					col.rgb += _DissColor.rgb * _Illuminate;
				}
				return col;
			}
			ENDCG
		}
	}
	Fallback "Mobile/Particles/Alpha Blended"
}
