// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
Shader "UE/Terrain/After LightMap/Terrain_For_Snow" {
	Properties {
		_Splat0 ("Layer 1", 2D) = "white" {}
		_Splat1 ("Layer 2", 2D) = "white" {}
		_Splat2 ("Layer 3", 2D) = "white" {}
		_Splat3 ("Layer 4", 2D) = "white" {}
		_Control ("Control (RGBA)", 2D) = "white" {}
		_Cubemap ("CubeMap", Cube) = "" {}
		_reflectFactor ("reflect factor", Range(0, 1)) = 1
		_LightScale ("Light Scale", Range(0.5, 4)) = 1
		_TerrainBounds ("Terrain Bounds (MinX, MinZ, SizeX, SizeZ)", Vector) = (-256, -192, 512, 384)
	}
	SubShader {
		Tags { "Queue"="Geometry" "RenderType"="Opaque" }
		LOD 200
		Pass {
			Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#include "UnityCG.cginc"
			#include "../UELightmapDecode.cginc"
			float4 _TerrainBounds;
			sampler2D _Control;
			sampler2D _Splat0;
			sampler2D _Splat1;
			sampler2D _Splat2;
			sampler2D _Splat3;
			float4 _Control_ST;
			float4 _Splat0_ST;
			float4 _Splat1_ST;
			float4 _Splat2_ST;
			float4 _Splat3_ST;
			float _LightScale;
			samplerCUBE _Cubemap;
			float _reflectFactor;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
				float2 texcoord1 : TEXCOORD1;
			};
			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float2 lmap : TEXCOORD1;
				float3 worldRefl : TEXCOORD3;
				UNITY_FOG_COORDS(4)
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				// The original used mesh UV0 (whole-terrain 0..1), but the rebuilt terrain chunks carry per-chunk UV0,
				// so derive the same whole-terrain UV from world XZ and the terrain bounds.
				float3 wpos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.uv = (_TerrainBounds.z > 0.001 && _TerrainBounds.w > 0.001) ? (wpos.xz - _TerrainBounds.xy) / _TerrainBounds.zw : v.texcoord;
				o.lmap = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
				// reflection of the view vector about the terrain up axis
				float3 toVert = mul(unity_ObjectToWorld, v.vertex).xyz - _WorldSpaceCameraPos;
				float3 up = normalize(mul((float3x3)unity_ObjectToWorld, float3(0.0, 1.0, 0.0)));
				o.worldRefl = toVert - 2.0 * up * dot(up, toVert);
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 ctrl = tex2D(_Control, i.uv);
				// original: plain weighted sum of the 4 layers (no normalisation by the weight total)
				fixed3 col = tex2D(_Splat0, i.uv * _Splat0_ST.xy + _Splat0_ST.zw).rgb * ctrl.r
					+ tex2D(_Splat1, i.uv * _Splat1_ST.xy + _Splat1_ST.zw).rgb * ctrl.g
					+ tex2D(_Splat2, i.uv * _Splat2_ST.xy + _Splat2_ST.zw).rgb * ctrl.b
					+ tex2D(_Splat3, i.uv * _Splat3_ST.xy + _Splat3_ST.zw).rgb * ctrl.a;
				half3 lm = UEDecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, i.lmap));
				// original: col * (2 * lightmap), no clamp / soft knee
				half3 effLM = lm * (_LightScale > 0.01 ? _LightScale : 1.0);
				col *= effLM;
				// snow sparkle: cubemap weighted by the control map BLUE channel
				col += texCUBE(_Cubemap, i.worldRefl).rgb * effLM * (ctrl.b * _reflectFactor);
				fixed4 c = fixed4(col, 0.0);
				UNITY_APPLY_FOG(i.fogCoord, c);
				return c;
			}
			ENDCG
		}
	}
	Fallback Off
}
