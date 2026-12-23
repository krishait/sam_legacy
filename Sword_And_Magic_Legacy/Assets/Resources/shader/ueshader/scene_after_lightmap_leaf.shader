// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
Shader "UE/Scene/After lightMap/Scene_after_lightmap_leaf" {
	Properties {
		_MainTex ("Base (RGB) Alpha (A)", 2D) = "white" {}
		_Cutoff ("cut off ", Range(0, 1)) = 0.1
		_SecondaryFactor ("Factor for up and fown bending", Float) = 2.5
		_windParam ("wind param ", Vector) = (0,0,0,0)
		_LightScale ("LightScale", Float) = 1
		_ReimportTag ("", Float) = 1
	}
	SubShader {
		Tags { "Queue"="AlphaTest" "IgnoreProjector"="True" "RenderType"="TransparentCutout" }
		LOD 200
		Pass {
			Tags { "Queue"="AlphaTest" "IgnoreProjector"="True" "RenderType"="TransparentCutout" }
			Cull Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#pragma multi_compile LIGHTMAP_OFF LIGHTMAP_ON
			#include "UnityCG.cginc"
			#include "UELightmapDecode.cginc"
			sampler2D _MainTex;
			float4 _MainTex_ST;
			float _Cutoff;
			float _LightScale;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
				float2 texcoord1 : TEXCOORD1;
			};
			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float2 lmap : TEXCOORD1;
				UNITY_FOG_COORDS(2)
			};

			// the original leaf shaders have no vertex animation (static geometry => no shimmering)
			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.lmap = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 c = tex2D(_MainTex, i.uv);
				if (c.a < _Cutoff) discard;
				float scale = (_LightScale > 0.01 ? _LightScale : 1.0);
			#ifdef LIGHTMAP_ON
				half3 lm = UEDecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, i.lmap));
				c.rgb *= lm * scale;
			#else
				c.rgb *= scale;
			#endif
				UNITY_APPLY_FOG(i.fogCoord, c);
				return c;
			}
			ENDCG
		}
	}
	Fallback Off
}
