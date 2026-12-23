Shader "UE/MobileDissolveUnlitBuilding" {
	Properties {
		_DissolvePower ("Dissolve Power", Range(0, 1)) = 0
		_startFactor ("Start Power", Range(0, 1)) = 0.05
		_DissolveEmissionColor ("Dissolve Emission Color", Vector) = (1,1,1,1)
		_MainTex ("Main Texture", 2D) = "white" {}
		_DissolveTex ("Dissolve Texture", 2D) = "white" {}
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
			sampler2D _DissolveTex;
			float4 _DissolveTex_ST;
			float _DissolvePower;
			float _startFactor;
			fixed4 _DissolveEmissionColor;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float2 uvDissolve : TEXCOORD1;
			};

			v2f vert (appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.uvDissolve = TRANSFORM_TEX(v.texcoord, _DissolveTex);
				return o;
			}

			fixed4 frag (v2f i) : SV_Target {
				half dissolve = tex2D(_DissolveTex, i.uvDissolve).r;
				clip(dissolve - _DissolvePower);

				fixed4 col = tex2D(_MainTex, i.uv);
				
				half border = dissolve - _DissolvePower;
				if (border < _startFactor) {
					col.rgb = lerp(_DissolveEmissionColor.rgb, col.rgb, border / max(0.001, _startFactor));
				}
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
