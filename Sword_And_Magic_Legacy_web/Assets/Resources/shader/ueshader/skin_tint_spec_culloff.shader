Shader "UE/Character/Skin_tint_spec_culloff_doubleFace" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
		_lightPos ("light pos", Vector) = (0,10,0,0)
		_tintColor ("Tint Color", Color) = (0.5,0.5,0.5,1)
		_SpecColor ("Specular Color", Vector) = (0.5,0.5,0.5,1)
		_SpecPercent ("Specular Percent", Range(0, 1)) = 0.5
		_ambientFactor ("ambient Factor", Range(0, 1)) = 0.5
		_cullOff ("cull off", Float) = 0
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
			float4 _lightPos;
			fixed4 _tintColor;
			fixed4 _SpecColor;
			float _SpecPercent;
			float _ambientFactor;

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 worldNormal : TEXCOORD2;
				float3 worldPos : TEXCOORD1;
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
				fixed cutoff = _Cutoff > 0.01 ? _Cutoff : 0.5;
				clip(alpha - cutoff);

				float3 n = normalize(i.worldNormal);
				float3 l = length(_WorldSpaceLightPos0.xyz) > 0.01 ? normalize(_WorldSpaceLightPos0.xyz) : (length(_lightPos.xyz) > 0.01 ? normalize(_lightPos.xyz) : float3(0.577, 0.577, 0.577));
				float3 v = normalize(_WorldSpaceCameraPos - i.worldPos);
				float3 h = normalize(l + v);

				float ndl = max(0.0, dot(n, l));
				float spec = pow(max(0.0, dot(n, h)), 16.0) * _SpecPercent;

				fixed3 tint = _tintColor.rgb * 2.0;
				col.rgb = col.rgb * tint * (_ambientFactor + ndl) + _SpecColor.rgb * spec;
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
