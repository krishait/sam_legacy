Shader "UE/Scene/After lightMap/normal scn obj" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_LightScale ("Light Scale", Range(0.5, 4)) = 1
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 150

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
			float _LightScale;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
				float2 texcoord1 : TEXCOORD1;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
			#ifdef LIGHTMAP_ON
				float2 lmap : TEXCOORD1;
			#endif
				UNITY_FOG_COORDS(2)
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
			#ifdef LIGHTMAP_ON
				o.lmap = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
			#endif
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 col = tex2D(_MainTex, i.uv);
			#ifdef LIGHTMAP_ON
				half3 lm = UEDecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, i.lmap));
				float scale = _LightScale > 0.01 ? _LightScale : 1.0;
				col.rgb *= lm * scale;
			#endif

				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
