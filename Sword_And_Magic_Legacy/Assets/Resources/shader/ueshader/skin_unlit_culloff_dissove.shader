Shader "UE/Character/Monster_dissove" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_dissoveTex ("dissove (RGB)", 2D) = "white" {}
		_dissoveFactor ("dissoveFactor", Range(0, 1)) = 0
		_dissoveLineInnerWidth ("dissoveLineInnerWidth", Range(0, 0.2)) = 0.02
		_dissoveLineOuterWidth ("dissoveLineOuterWidth", Range(0, 0.2)) = 0.05
		_dissoveLineInnerColor ("dissoveLineInnerColor", Vector) = (1,1,1,1)
		_dissoveLineOuterColor ("dissoveLineOuterColor", Vector) = (1,0.5,0,1)
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 200
		Cull Off

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _dissoveTex;
			float4 _dissoveTex_ST;
			float _dissoveFactor;
			float _dissoveLineInnerWidth;
			float _dissoveLineOuterWidth;
			fixed4 _dissoveLineInnerColor;
			fixed4 _dissoveLineOuterColor;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float2 uvDis : TEXCOORD1;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.uvDis = TRANSFORM_TEX(v.texcoord, _dissoveTex);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				half dis = tex2D(_dissoveTex, i.uvDis).r;
				clip(dis - _dissoveFactor);

				fixed4 col = tex2D(_MainTex, i.uv);
				half border = dis - _dissoveFactor;
				if (border < _dissoveLineInnerWidth) {
					col.rgb = _dissoveLineInnerColor.rgb;
				} else if (border < _dissoveLineOuterWidth) {
					col.rgb = lerp(_dissoveLineOuterColor.rgb, col.rgb, (border - _dissoveLineInnerWidth) / max(0.001, (_dissoveLineOuterWidth - _dissoveLineInnerWidth)));
				}
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
