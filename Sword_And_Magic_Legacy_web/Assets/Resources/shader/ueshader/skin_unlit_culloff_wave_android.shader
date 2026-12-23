// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
Shader "Hidden/UE/Character/Monster_Wave_Android" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_flash ("flash factor", Range(0, 1)) = 0
		_flashColor ("flash Color", Color) = (0.5,0.5,0.5,1)
		_SecondaryFactor ("Factor for up and fown bending", Float) = 2.5
		_windParam ("wind param ", Vector) = (0,0,0,0)
	}
	SubShader {
		Tags { "Queue"="Geometry" "IgnoreProjector"="True" "RenderType"="Opaque" }
		LOD 200
		Pass {
			Tags { "Queue"="Geometry" "IgnoreProjector"="True" "RenderType"="Opaque" }
			Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			sampler2D _AlphaTex;
			float _flash;
			float4 _flashColor;
			float _SecondaryFactor;
			float4 _windParam;

			// TerrainEngine-style smooth triangle wave used by the original wind code
			float4 UE_SmoothCurve(float4 x) { return x * x * (3.0 - 2.0 * x); }

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
				float3 normal : NORMAL;
				fixed4 color : COLOR;
			};
			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
			};

			v2f vert(appdata_t v) {
				v2f o;
				float4 pos = v.vertex;
				float4 windParams = float4(0.0, v.color.g, v.color.r, v.color.b);
				float objPhase = dot(float3(unity_ObjectToWorld[3][0], unity_ObjectToWorld[3][1], unity_ObjectToWorld[3][2]), 1.0);
				float2 wavesIn = _Time.yy + v.vertex.xz * 0.3 + float2(dot(v.vertex.xyz, (windParams.y + objPhase).xxx), objPhase);
				float4 waves = abs(frac((frac(wavesIn.xxyy * float4(1.975, 0.793, 0.375, 0.193)) * 2.0 - 1.0) + 0.5) * 2.0 - 1.0);
				waves = UE_SmoothCurve(waves);
				float2 wavesSum = waves.xz + waves.yw;
				float3 bend;
				bend.xz = (windParams.y * 0.1 * v.normal * sign(v.normal)).xz;
				bend.y = windParams.z * 0.3 * _SecondaryFactor;
				pos.xyz += (wavesSum.xyx * bend + _windParam.xyz * wavesSum.y * windParams.w) * _windParam.w;
				pos.xyz += windParams.w * _windParam.xyz * _windParam.w;
				o.pos = UnityObjectToClipPos(float4(pos.xyz, 1.0));
				o.uv = v.texcoord;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 mainTex = tex2D(_MainTex, i.uv);
				// original always cuts the texture by its mask (no _Cutoff switch)
				if (tex2D(_AlphaTex, i.uv).r <= 0.3) discard;
				return fixed4(mainTex.rgb + _flashColor.rgb * _flash, 0.0);
			}
			ENDCG
		}
	}
	Fallback Off
}
