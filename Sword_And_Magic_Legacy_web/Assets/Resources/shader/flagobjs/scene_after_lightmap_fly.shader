Shader "UE/Scene/After lightMap/FLAG" {
	Properties {
		_MainTex ("Base (RGB) Gloss (A)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
		_Wind ("Wind params", Vector) = (1,1,1,1)
		_WindEdgeFlutter ("Wind edge fultter factor", Float) = 0.5
		_WindEdgeFlutterFreqScale ("Wind edge fultter freq scale", Float) = 0.5
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		// Original FLAG is Cull Back: the banner meshes have separate front/back layers facing outward, a few cm apart.
		// With Cull Off both layers draw from every side and z-fight on Android (lower depth precision) at distance.
		Cull Back
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#pragma target 3.0
			#include "UnityCG.cginc"
			#include "../UELightmapDecode.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _AlphaTex;
			float _Cutoff;
			float4 _Wind;
			float _WindEdgeFlutter;
			float _WindEdgeFlutterFreqScale;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
				float2 texcoord1 : TEXCOORD1;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float2 lmap : TEXCOORD2;
				UNITY_FOG_COORDS(1)
			};

			v2f vert(appdata_t v) {
				v2f o;
				float wave = sin(_Time.y * _Wind.w * 5.0 * _WindEdgeFlutterFreqScale + v.texcoord.x * 10.0) * v.texcoord.x * _WindEdgeFlutter;
				v.vertex.xyz += _Wind.xyz * wave * 0.1;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.lmap = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 col = tex2D(_MainTex, i.uv);
				fixed alpha = min(col.a, tex2D(_AlphaTex, i.uv).r);
				fixed cutoff = _Cutoff > 0.01 ? _Cutoff : 0.5;
				clip(alpha - cutoff);
				// Claude 2026-11-04: original FLAG lights the flag by the lightmap (tex * 2 * lm)
				// The flag charts in the lightmap are tiny (15-30 px); with mipmaps a distant flag reads a mip
				// where the chart is mixed with the black atlas padding and it flickers as it waves -> always mip 0.
				col.rgb *= UEDecodeLightmap(UNITY_SAMPLE_TEX2D_LOD(unity_Lightmap, i.lmap, 0));
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
