Shader "UE/Scene/After lightMap/Jinbi" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_MatCap ("MatCap (RGB)", 2D) = "white" {}
		_AddFactor ("Add Factor", Range(0, 2)) = 1
		_flashFactor ("flash factor", Range(-1, 1)) = 0.5
		_ReimportTag ("", Float) = 1
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 200

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#pragma multi_compile LIGHTMAP_OFF LIGHTMAP_ON
			#include "UnityCG.cginc"
			#include "UELightmapDecode.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _AlphaTex;
			sampler2D _MatCap;
			float _AddFactor;
			float _flashFactor;

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 texcoord : TEXCOORD0;
				float2 texcoord1 : TEXCOORD1;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float2 capUV : TEXCOORD1;
			#ifdef LIGHTMAP_ON
				float2 lmap : TEXCOORD2;
			#endif
				UNITY_FOG_COORDS(3)
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
			#ifdef LIGHTMAP_ON
				o.lmap = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
			#endif

				float3 worldNorm = UnityObjectToWorldNormal(v.normal);
				float3 viewNorm = mul((float3x3)UNITY_MATRIX_V, worldNorm);
				o.capUV = viewNorm.xy * 0.5 + 0.5;

				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 col = tex2D(_MainTex, i.uv);
				fixed4 cap = tex2D(_MatCap, i.capUV);
				fixed alpha = tex2D(_AlphaTex, i.uv).r;

				// Original sparkling pulse:
				float flash = saturate(sin(_Time.z) + _flashFactor);
				col.rgb += (cap.rgb * _AddFactor) * (flash * alpha);

			#ifdef LIGHTMAP_ON
				// Apply scene lightmap
				half3 lm = UEDecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, i.lmap));
				col.rgb *= lm;
			#endif

				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
