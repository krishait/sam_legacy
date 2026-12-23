// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
Shader "UE/Scene/After lightMap/grass_blend_power" {
	Properties {
		_MainTex ("Base (RGB) Alpha (A)", 2D) = "white" {}
		_SecondaryFactor ("Factor for up and fown bending", Float) = 2.5
	}
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" }
		LOD 100
		Pass {
			Tags { "Queue"="Transparent" "RenderType"="Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_ST;
			float _SecondaryFactor;
			float _power;   // global, set by the game

			// TerrainEngine-style smooth triangle wave used by the original wind code
			float4 UE_SmoothCurve(float4 x) { return x * x * (3.0 - 2.0 * x); }

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				fixed4 color : COLOR;
				float2 texcoord : TEXCOORD0;
			};
			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
			};

			v2f vert(appdata_t v) {
				v2f o;
				float4 windParams = float4(0.0, v.color.g, v.color.r, v.color.b);
				float objPhase = dot(float3(unity_ObjectToWorld[3][0], unity_ObjectToWorld[3][1], unity_ObjectToWorld[3][2]), 1.0);
				float2 wavesIn = _Time.yy + v.vertex.xz * 0.3 + float2(dot(v.vertex.xyz, (windParams.y + objPhase).xxx), objPhase);
				float p = max(1.0, _power);
				float4 waves = abs(frac(((frac(wavesIn.xxyy * float4(1.975, 0.793, 0.375, 0.193) + unity_ObjectToWorld[2][1]) * 2.0 - 1.0) * 0.5) * p + 0.5) * 2.0 - 1.0);
				waves = UE_SmoothCurve(waves);
				float2 wavesSum = waves.xz + waves.yw;
				float3 bend;
				bend.xz = (windParams.y * 0.1 * v.normal * sign(v.normal)).xz;
				bend.y = windParams.z * 0.3 * _SecondaryFactor;
				float3 wind = mul((float3x3)unity_WorldToObject, float3(0.1 + _power * 0.04, 0.0, 0.0));
				float3 pos = v.vertex.xyz + (wavesSum.xyx * bend + wind * wavesSum.y * windParams.w);
				pos += windParams.w * wind;
				o.pos = UnityObjectToClipPos(float4(pos, 1.0));
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
	}
	Fallback Off
}
