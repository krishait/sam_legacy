// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
Shader "UE/Scene/Grass Unlit-Lightmap-Wind Alpha Blended" {
	Properties {
		_MainTex ("Base (RGB) Alpha (A)", 2D) = "white" {}
		_Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
		_SecondaryFactor ("Factor for up and fown bending", Float) = 2.5
		_ReimportTag ("", Float) = 1
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		Pass {
			Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile LIGHTMAP_OFF LIGHTMAP_ON
			#include "UnityCG.cginc"
			#include "../UELightmapDecode.cginc"
			sampler2D _MainTex;
			float4 _MainTex_ST;
			float _SecondaryFactor;
			float4 _Wind;   // global, set by the game

			// TerrainEngine-style smooth triangle wave used by the original wind code
			float4 UE_SmoothCurve(float4 x) { return x * x * (3.0 - 2.0 * x); }

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				fixed4 color : COLOR;
				float2 texcoord : TEXCOORD0;
				float2 texcoord1 : TEXCOORD1;
			};
			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float2 lmap : TEXCOORD1;
				fixed4 color : COLOR;
			};

			v2f vert(appdata_t v) {
				v2f o;
				float4 windParams = float4(0.0, v.color.g, v.color.r, v.color.b);
				float objPhase = dot(float3(unity_ObjectToWorld[3][0], unity_ObjectToWorld[3][1], unity_ObjectToWorld[3][2]), 1.0);
				float2 wavesIn = _Time.yy + v.vertex.xz * 0.3 + float2(dot(v.vertex.xyz, (windParams.y + objPhase).xxx), objPhase);
				float4 waves = abs(frac((frac(wavesIn.xxyy * float4(1.975, 0.793, 0.375, 0.193)) * 2.0 - 1.0) + 0.5) * 2.0 - 1.0);
				waves = UE_SmoothCurve(waves);
				float2 wavesSum = waves.xz + waves.yw;
				float3 bend;
				bend.xz = (windParams.y * 0.1 * v.normal * sign(v.normal)).xz;
				bend.y = windParams.z * 0.3 * _SecondaryFactor;
				float3 pos = v.vertex.xyz + (wavesSum.xyx * bend + _Wind.xyz * wavesSum.y * windParams.w) * 0.5;
				pos += windParams.w * _Wind.xyz * 0.5;
				o.pos = UnityObjectToClipPos(float4(pos, 1.0));
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.lmap = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
				o.color = v.color;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 t = tex2D(_MainTex, i.uv);
				fixed4 c = fixed4(t.rgb * i.color.a, t.a);
			#ifdef LIGHTMAP_ON
				half3 lm = UEDecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, i.lmap));
				c.rgb *= lm;
			#endif
				return c;
			}
			ENDCG
		}
	}
	Fallback Off
}
