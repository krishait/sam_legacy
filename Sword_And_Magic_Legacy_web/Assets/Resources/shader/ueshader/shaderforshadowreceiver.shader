Shader "UE/Shadow/Shadow_Receiver" {
	Properties {
		_ShadowTex ("Cookie", 2D) = "white" {}
		_ShadowStrength ("Shadow Strength", Range(0, 1)) = 0.45
	}
	SubShader {
		Tags { "Queue"="Transparent-100" "RenderType"="Transparent" }
		Pass {
			ZWrite Off
			Cull Off
			ColorMask RGB
			Blend DstColor Zero
			Offset -1, -1

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			float4x4 _ProjectorMatrix;
			float4x4 _ProjectorMatrix2;
			float4x4 unity_Projector;
			float4 _ShadowLightDir;
			sampler2D _ShadowTex;
			float4 _ShadowTex_TexelSize;
			fixed _ShadowStrength;

			struct appdata {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
			};

			struct v2f {
				float4 uvShadow : TEXCOORD0;
				float4 pos : SV_POSITION;
				float3 worldPos : TEXCOORD1;
				float3 worldNormal : TEXCOORD2;
			};

			v2f vert(appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				float4 worldPos = mul(unity_ObjectToWorld, v.vertex);
				if (abs(_ProjectorMatrix[3][3]) > 0.01) {
					o.uvShadow = mul(_ProjectorMatrix, worldPos);
				} else if (abs(_ProjectorMatrix2[3][3]) > 0.01) {
					o.uvShadow = mul(_ProjectorMatrix2, worldPos);
				} else {
					o.uvShadow = mul(unity_Projector, v.vertex);
				}
				o.worldPos = worldPos.xyz;
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				if (i.uvShadow.w <= 0.0) {
					return fixed4(1, 1, 1, 1);
				}
				float2 uv = i.uvShadow.xy / i.uvShadow.w;
				if (uv.x <= 0.002 || uv.x >= 0.998 || uv.y <= 0.002 || uv.y >= 0.998) {
					return fixed4(1, 1, 1, 1);
				}

				float2 stepUV = _ShadowTex_TexelSize.xy * 1.75;
				if (dot(stepUV, stepUV) < 1e-12) {
					stepUV = float2(0.0006, 0.0006);
				}
				float4 s00 = tex2D(_ShadowTex, uv + float2(-stepUV.x, -stepUV.y));
				float4 s10 = tex2D(_ShadowTex, uv + float2(0.0,       -stepUV.y));
				float4 s20 = tex2D(_ShadowTex, uv + float2( stepUV.x, -stepUV.y));
				float4 s01 = tex2D(_ShadowTex, uv + float2(-stepUV.x,  0.0));
				float4 s11 = tex2D(_ShadowTex, uv);
				float4 s21 = tex2D(_ShadowTex, uv + float2( stepUV.x,  0.0));
				float4 s02 = tex2D(_ShadowTex, uv + float2(-stepUV.x,  stepUV.y));
				float4 s12 = tex2D(_ShadowTex, uv + float2(0.0,        stepUV.y));
				float4 s22 = tex2D(_ShadowTex, uv + float2( stepUV.x,  stepUV.y));

				float4 texS = (s00 + s20 + s02 + s22) * 0.0625
				            + (s10 + s01 + s21 + s12) * 0.125
				            + s11 * 0.25;

				float shadow = saturate(texS.r);
				if (shadow >= 0.999) {
					return fixed4(1, 1, 1, 1);
				}

				float normalAtten = 1.0;
				float normLenSq = dot(i.worldNormal, i.worldNormal);
				if (normLenSq > 0.001) {
					float3 N = i.worldNormal * rsqrt(normLenSq);
					normalAtten = smoothstep(-0.35, -0.05, N.y);
					if (dot(_ShadowLightDir.xyz, _ShadowLightDir.xyz) > 0.001) {
						float3 toSun = -normalize(_ShadowLightDir.xyz);
						normalAtten *= smoothstep(-0.05, 0.2, dot(N, toSun));
					}
				}

				float weight = texS.a;
				float depthHeightAtten = 1.0;
				if (weight > 0.001 && _ShadowLightDir.w > 0.1) {
					float casterZ = texS.g / weight;
					float casterY = texS.b / weight;
					float rayDelta = (i.uvShadow.z - casterZ) * _ShadowLightDir.w;
					float heightDelta = i.worldPos.y - casterY;
					float rayAtten = smoothstep(-0.4, -0.05, rayDelta) * (1.0 - smoothstep(6.5, 9.5, rayDelta));
					float heightAtten = (1.0 - smoothstep(0.6, 1.2, heightDelta)) * smoothstep(-6.5, -4.5, heightDelta);
					depthHeightAtten = rayAtten * heightAtten;
				}

				fixed strength = _ShadowStrength > 0.01 ? _ShadowStrength : 0.45;
				float borderFade = saturate(min(min(uv.x, 1.0 - uv.x), min(uv.y, 1.0 - uv.y)) * 16.0);
				float validShadow = normalAtten * depthHeightAtten * borderFade;
				float shadowFactor = lerp(1.0, lerp(1.0 - strength, 1.0, shadow), validShadow);
				return fixed4(shadowFactor, shadowFactor, shadowFactor, 1.0);
			}
			ENDCG
		}
	}

	Fallback "Unlit/Transparent"
}

