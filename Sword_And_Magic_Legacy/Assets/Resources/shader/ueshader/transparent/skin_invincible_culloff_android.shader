Shader "Hidden/UE/Character/RimForBuff_Android" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_RimColor ("Rim Color ", Vector) = (0.96,0.89,0,1)
		_RimPower ("Rim Power", Range(0.3, 10)) = 0.4
		_RimColor1 ("Rim Color1 ", Vector) = (0.96,0.89,0,1)
		_RimPower1 ("Rim Power1 ", Range(0.3, 10)) = 0.4
		_RimIntensity ("Rim Intensity", Range(0, 2)) = 0.5
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		LOD 200
		// Replaces the character material while a buff is active: draw the texture
		// normally and add the rim on top (additive blending washed the model out).
		Blend SrcAlpha OneMinusSrcAlpha
		Cull Off ZWrite On

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _AlphaTex;
			fixed4 _RimColor;
			float _RimPower;
			fixed4 _RimColor1;
			float _RimPower1;
			float _RimIntensity;

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 worldNormal : TEXCOORD2;
				float3 worldView : TEXCOORD1;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.worldView = _WorldSpaceCameraPos - worldPos;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 col = tex2D(_MainTex, i.uv);
				col.a = tex2D(_AlphaTex, i.uv).r;
				float3 n = normalize(i.worldNormal);
				float3 v = normalize(i.worldView);
				float rim = 1.0 - saturate(dot(v, n));
				fixed3 rimGlow = _RimColor.rgb * pow(rim, _RimPower) + _RimColor1.rgb * pow(rim, _RimPower1);
				return fixed4(saturate(col.rgb + rimGlow * _RimIntensity), col.a);
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
