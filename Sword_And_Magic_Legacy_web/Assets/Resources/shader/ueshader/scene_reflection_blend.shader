// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
// The original shows ONLY the planar reflection; _MainTex contributes just the alpha (mainTex.a * 2 * tint.a),
// blended over what lies beneath (SrcAlpha/OneMinusSrcAlpha, RGB only, ZWrite Off).
Shader "UE/Scene/Scene_reflection_blend" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_ReflectionTex ("Internal Reflection", 2D) = "" {}
		_tintColor ("Tint Color", Color) = (0.5,0.5,0.5,1)
	}
	SubShader {
		Tags { "Queue"="Transparent-50" "IgnoreProjector"="True" "RenderType"="Transparent" }
		LOD 200
		Pass {
			Tags { "Queue"="Transparent-50" "IgnoreProjector"="True" "RenderType"="Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ColorMask RGB
			ZWrite Off
			Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _ReflectionTex;
			float4 _tintColor;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float4 screenPos : TEXCOORD1;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.screenPos = ComputeScreenPos(o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 c = tex2D(_MainTex, i.uv) * 2.0 * _tintColor;
				fixed4 refl = tex2Dproj(_ReflectionTex, UNITY_PROJ_COORD(i.screenPos));
				return fixed4(refl.rgb, c.a);
			}
			ENDCG
		}
	}
	Fallback Off
}
