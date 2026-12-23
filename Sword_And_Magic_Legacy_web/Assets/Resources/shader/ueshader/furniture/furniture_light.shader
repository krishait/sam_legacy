Shader "UE/Furniture/Light" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "black" {}
		_ChannelMap ("Chanelmap", 2D) = "black" {}
		_ReflectMap ("Reflectmap", 2D) = "white" {}
		_AmbientColor ("_AmbientColor", Vector) = (0.8,0.8,0.8,0.8)
		_DiffuseColor ("_DiffuseColor", Vector) = (1,1,1,1)
		_PointLight0Attenuation ("PointLight0 Attenuation", Range(1, 20)) = 3
		_BiLuColor ("_BiLuColor", Vector) = (1,1,1,1)
		_PointLight1Attenuation ("PointLight1 Attenuation", Range(1, 20)) = 3
		_PointLight2Attenuation ("DirLightLight2 Attenuation", Range(0, 10)) = 1
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 200

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _ChannelMap;
			sampler2D _ReflectMap;
			fixed4 _AmbientColor;
			fixed4 _DiffuseColor;
			float _PointLight0Attenuation;
			fixed4 _BiLuColor;
			float _PointLight1Attenuation;
			float _PointLight2Attenuation;

			float4 _LightPostion0;
			float4 _LightPostion1;
			float4 _DirLight;

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 worldPos : TEXCOORD1;
				float3 worldNormal : TEXCOORD2;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 mainCol = tex2D(_MainTex, i.uv);
				fixed4 ch = tex2D(_ChannelMap, i.uv);
				fixed4 refl = tex2D(_ReflectMap, i.uv);

				float3 n = normalize(i.worldNormal);
				float3 lightDir = normalize(_DirLight.xyz);
				float ndl = max(0.0, dot(n, lightDir)) * _PointLight2Attenuation;

				// Light 0
				float3 toLight0 = _LightPostion0.xyz - i.worldPos;
				float dist0 = length(toLight0);
				float atten0 = 1.0 / (1.0 + (dist0 / max(0.1, _PointLight0Attenuation)));
				float ndl0 = max(0.0, dot(n, normalize(toLight0))) * atten0;

				// Light 1 (BiLu)
				float3 toLight1 = _LightPostion1.xyz - i.worldPos;
				float dist1 = length(toLight1);
				float atten1 = 1.0 / (1.0 + (dist1 / max(0.1, _PointLight1Attenuation)));
				float ndl1 = max(0.0, dot(n, normalize(toLight1))) * atten1;

				fixed3 lighting = _AmbientColor.rgb + _DiffuseColor.rgb * ndl + ndl0 + _BiLuColor.rgb * ndl1;
				fixed3 finalColor = mainCol.rgb * lighting + refl.rgb * ch.g;
				return fixed4(finalColor, mainCol.a);
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
