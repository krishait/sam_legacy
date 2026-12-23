Shader "UE/Scene/Water/FX/Water" {
	Properties {
		_WaveScale ("Wave scale", Range(0.01, 0.15)) = 0.063
		_ReflDistort ("Reflection distort", Range(0, 1.5)) = 0.44
		_RefrDistort ("Refraction distort", Range(0, 1.5)) = 0.4
		_RefrColor ("Refraction color", Vector) = (0.34, 0.85, 0.92, 1)
		_Fresnel ("Fresnel (A) ", 2D) = "white" {}
		_BumpMap ("Normalmap ", 2D) = "bump" {}
		WaveSpeed ("Wave speed (map1 x,y; map2 x,y)", Vector) = (19, 9, -16, -7)
		_ReflectiveColor ("Reflective color (RGB) fresnel (A) ", 2D) = "white" {}
		_ReflectiveColorCube ("Reflective color cube (RGB) fresnel (A)", Cube) = "_Skybox" {}
		_HorizonColor ("Simple water horizon color", Vector) = (0.172, 0.463, 0.435, 1)
		_ReflectionTex ("Internal Reflection", 2D) = "white" {}
		_RefractionTex ("Internal Refraction", 2D) = "white" {}
		_shineness ("Spec pow", Float) = 250
		_SpecColor ("SpecColor Color ", Vector) = (0.5, 0.5, 0.5, 1)
		_lightPos ("light pos", Vector) = (0, 10, 0, 0)
	}
	SubShader {
		Tags { "Queue"="Transparent-10" "IgnoreProjector"="True" "RenderType"="Transparent" }
		Pass {
			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#pragma multi_compile WATER_SIMPLE WATER_REFLECTIVE WATER_REFRACTIVE
			#include "UnityCG.cginc"

			float _WaveScale;
			float _ReflDistort;
			float _RefrDistort;
			fixed4 _RefrColor;
			sampler2D _BumpMap;
			float4 _BumpMap_ST;
			sampler2D _Fresnel;
			sampler2D _ReflectiveColor;
			samplerCUBE _ReflectiveColorCube;
			float4 WaveSpeed;
			fixed4 _HorizonColor;
			sampler2D _ReflectionTex;
			sampler2D _RefractionTex;
			float _shineness;
			fixed4 _SpecColor;
			float4 _lightPos;

			float4x4 _WaveMatrix;
			float4x4 _WaveMatrix2;

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float4 tangent : TANGENT;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float4 screenPos : TEXCOORD0;
				float2 uv1 : TEXCOORD1;
				float2 uv2 : TEXCOORD2;
				float3 worldView : TEXCOORD3;
				float3 worldNormal : TEXCOORD4;
				float3 worldTangent : TEXCOORD5;
				float3 worldBinormal : TEXCOORD6;
				UNITY_FOG_COORDS(7)
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.screenPos = ComputeScreenPos(o.pos);
				float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.worldView = _WorldSpaceCameraPos - worldPos;

				float3 wNormal = UnityObjectToWorldNormal(v.normal);
				float3 wTangent = UnityObjectToWorldDir(v.tangent.xyz);
				float tangentSign = (abs(v.tangent.w) > 0.001) ? v.tangent.w : 1.0;
				tangentSign *= unity_WorldTransformParams.w;

				if (dot(wNormal, wNormal) < 0.1) wNormal = float3(0, 1, 0);
				if (dot(wTangent, wTangent) < 0.1) wTangent = float3(1, 0, 0);
				float3 wBinormal = cross(wNormal, wTangent) * tangentSign;
				if (dot(wBinormal, wBinormal) < 0.1) wBinormal = float3(0, 0, 1);

				o.worldNormal = normalize(wNormal);
				o.worldTangent = normalize(wTangent);
				o.worldBinormal = normalize(wBinormal);

				float2 baseUV = v.texcoord.xy;
				if (dot(baseUV, baseUV) < 0.00001) {
					baseUV = worldPos.xz * 0.05;
				}

				if (abs(_WaveMatrix[0][0]) > 0.0001) {
					o.uv1 = mul(_WaveMatrix, float4(baseUV, 0, 1)).xy;
					o.uv2 = mul(_WaveMatrix2, float4(baseUV, 0, 1)).xy;
				} else {
					o.uv1 = TRANSFORM_TEX(baseUV, _BumpMap) + WaveSpeed.xy * _Time.x * 0.01;
					o.uv2 = TRANSFORM_TEX(baseUV, _BumpMap) + WaveSpeed.zw * _Time.x * 0.01;
				}

				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				float3 viewDir = normalize(i.worldView);

				// Sample waves normal map twice for rolling wave interference
				fixed3 n1 = UnpackNormal(tex2D(_BumpMap, i.uv1));
				fixed3 n2 = UnpackNormal(tex2D(_BumpMap, i.uv2));
				fixed3 bump = normalize(n1 + n2);

				// Perturb world normal
				float3 wNormal = normalize(i.worldNormal);
				float3 wTangent = normalize(i.worldTangent);
				float3 wBinormal = normalize(i.worldBinormal);

				float distort = max(0.1, _ReflDistort);
				float3 normal = normalize(wNormal + (wTangent * bump.x + wBinormal * bump.y) * distort * 0.5);

				if (dot(normal, viewDir) < 0.0) {
					normal = -normal;
				}

				// Fresnel (Schlick approximation)
				float ndotv = saturate(dot(normal, viewDir));
				float fresnel = 0.02 + 0.98 * pow(1.0 - ndotv, 4.0);

				#if defined(WATER_REFRACTIVE)
				fixed4 fresnelTex = tex2D(_Fresnel, float2(1.0 - ndotv, 0.5));
				if (fresnelTex.a > 0.01) {
					fresnel = lerp(fresnel, fresnelTex.a, 0.5);
				}
				#endif

				// Environment Cubemap reflection
				float3 reflDir = reflect(-viewDir, normal);
				fixed4 cubeRefl = texCUBE(_ReflectiveColorCube, reflDir);

				fixed4 reflRamp = tex2D(_ReflectiveColor, float2(1.0 - ndotv, 0.5));

				fixed3 reflColor = cubeRefl.rgb;
				if (dot(reflColor, reflColor) < 0.02) {
					reflColor = (dot(reflRamp.rgb, reflRamp.rgb) > 0.02) ? reflRamp.rgb : lerp(_HorizonColor.rgb, fixed3(0.65, 0.82, 0.95), 0.75);
				}

				#if defined(WATER_REFLECTIVE) || defined(WATER_REFRACTIVE)
				float2 screenUV = i.screenPos.xy / max(0.0001, i.screenPos.w);
				float2 reflUV = screenUV + bump.xy * _ReflDistort * 0.05;
				fixed4 planarRefl = tex2D(_ReflectionTex, reflUV);
				if (dot(planarRefl.rgb, planarRefl.rgb) > 0.05) {
					reflColor = planarRefl.rgb;
				}
				#endif

				// Water base tint
				fixed3 waterBase = _HorizonColor.rgb * _RefrColor.rgb;

				// Blend water base with reflection based on Fresnel
				fixed3 finalRgb = lerp(waterBase, reflColor, fresnel);

				// Specular glint from sun / directional light
				float3 lightDir = normalize(_lightPos.xyz);
				if (dot(lightDir, lightDir) < 0.01) {
					lightDir = normalize(_WorldSpaceLightPos0.xyz);
				}
				if (dot(lightDir, lightDir) < 0.01) {
					lightDir = normalize(float3(0.3, 1.0, 0.4));
				}
				float3 halfDir = normalize(lightDir + viewDir);
				float nh = max(0.0, dot(normal, halfDir));
				float spec = pow(nh, max(1.0, _shineness));
				fixed3 specColor = _SpecColor.rgb;
				if (dot(specColor, specColor) < 0.001) {
					specColor = fixed3(0.85, 0.9, 0.95);
				}
				finalRgb += specColor * spec;

				// Semi-transparency:
				// Looking down: mostly transparent, tinted with _HorizonColor.rgb
				// Looking towards grazing angle: increasingly reflective and opaque
				float baseAlpha = saturate(_HorizonColor.a);
				if (baseAlpha < 0.02) {
					baseAlpha = 0.2;
				}
				fixed finalAlpha = saturate(baseAlpha + fresnel * (1.0 - baseAlpha) * 0.75);

				fixed4 finalColor = fixed4(finalRgb, finalAlpha);
				UNITY_APPLY_FOG(i.fogCoord, finalColor);
				return finalColor;
			}
			ENDCG
		}
	}
	Fallback "Transparent/Diffuse"
}
