Shader "Hidden/UE/Character/Blink_Android" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_Cutoff ("Alpha cutoff", Range(0, 1)) = 0.1
		_BlinkColor ("Blink Color", Color) = (0.5, 0.5, 0.5, 1.0)
		_BlinkSpeed ("Blink Speed", Float) = 6.0
		_BlinkIntensity ("Blink Intensity", Range(0.1, 5.0)) = 1.5
		_RimIntensity ("Rim Intensity", Range(0.0, 3.0)) = 1.0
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
			sampler2D _AlphaTex;
			float _Cutoff;
			fixed4 _BlinkColor;
			float _BlinkSpeed;
			float _BlinkIntensity;
			float _RimIntensity;

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 worldNormal : TEXCOORD1;
				float3 worldPos : TEXCOORD2;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 col = tex2D(_MainTex, i.uv);
				fixed alpha = min(col.a, tex2D(_AlphaTex, i.uv).r);
				if (_Cutoff > 0.01) {
					clip(alpha - _Cutoff);
				}

				float speed = _BlinkSpeed > 0.01 ? _BlinkSpeed : 6.0;
				float intensity = _BlinkIntensity > 0.01 ? _BlinkIntensity : 1.5;
				float rimIntensity = _RimIntensity > 0.0 ? _RimIntensity : 1.0;

				// Smooth rhythmic blink pulse (oscillating between 0 and 1)
				float pulse = 0.5 + 0.5 * sin(_Time.y * speed);

				// Silhouette / rim highlight for 3D outline glow
				float3 viewDir = normalize(_WorldSpaceCameraPos.xyz - i.worldPos);
				float3 norm = normalize(i.worldNormal);
				float rim = 1.0 - saturate(abs(dot(viewDir, norm)));
				float rimGlow = pow(rim, 2.5) * rimIntensity;

				// Additive flash maintaining model texture and vibrant colors
				fixed3 blinkAdd = _BlinkColor.rgb * (pulse * _BlinkColor.a * intensity);
				blinkAdd += _BlinkColor.rgb * (rimGlow * pulse * _BlinkColor.a);

				col.rgb += blinkAdd;
				return fixed4(col.rgb, alpha);
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
