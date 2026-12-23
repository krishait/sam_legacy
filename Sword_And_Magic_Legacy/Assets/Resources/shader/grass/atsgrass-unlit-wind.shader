// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
Shader "UE/Scene/atsGrass-Unlit-Wind" {
	Properties {
		_MainTex ("Base (RGB) Alpha (A)", 2D) = "white" {}
		_Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
		_IllumFactor ("Illumin Factor", Range(0, 2)) = 1
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		Pass {
			Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_ST;
			float _IllumFactor;
			float4 _GrassWind;   // global, set by the game

			// TerrainEngine-style smooth triangle wave used by the original wind code
			float4 UE_SmoothCurve(float4 x) { return x * x * (3.0 - 2.0 * x); }

			struct appdata_t {
				float4 vertex : POSITION;
				fixed4 color : COLOR;
				float2 texcoord : TEXCOORD0;
			};
			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
			};

			v2f vert(appdata_t v) {
				v2f o;
				float4 windParams = v.color.bbbb;
				float objPhase = dot(float3(unity_ObjectToWorld[3][0], unity_ObjectToWorld[3][1], unity_ObjectToWorld[3][2]), 1.0);
				float2 wavesIn = (v.vertex.xz * 0.3).xx + _Time.yy + float2(dot(v.vertex.xyz, (windParams.x + objPhase).xxx), objPhase);
				float4 waves = abs(frac((frac(wavesIn.xxyy * float4(1.975, 0.793, 0.375, 0.193)) - 1.0) + 0.5) * 2.0 - 1.0);
				waves = UE_SmoothCurve(waves);
				float3 pos = v.vertex.xyz + windParams.x * _GrassWind.xyz * (_GrassWind.w * waves.xyz);
				o.pos = UnityObjectToClipPos(float4(pos, 1.0));
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 t = tex2D(_MainTex, i.uv);
				return fixed4(t.rgb * _IllumFactor, t.a);
			}
			ENDCG
		}
	}
	Fallback Off
}
