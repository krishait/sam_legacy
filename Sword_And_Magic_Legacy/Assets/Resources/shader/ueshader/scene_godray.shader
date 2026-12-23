// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
// Additive (One One), ZWrite Off, Cull Off. View-space distance fade:
// near = clamp(dist/_FadeOutDistNear)^16, far = (1 - clamp((dist-_FadeOutDistFar)*0.2))^2;
// vertices are pulled in along the normal (scaled by vertex alpha) as the ray fades.
Shader "UE/Scene/Scene_GodRay_add" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_FadeOutDistNear ("Near fadeout dist", Float) = 5
		_FadeOutDistFar ("Far fadeout dist", Float) = 20
		_Multiplier ("Color multiplier", Float) = 1
		_ContractionAmount ("Near edge contraction amount", Float) = 1
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		LOD 100
		Pass {
			Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
			Blend One One
			ZWrite Off
			Cull Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float _FadeOutDistNear, _FadeOutDistFar, _Multiplier, _ContractionAmount;

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 texcoord : TEXCOORD0;
				fixed4 color : COLOR;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				fixed4 color : TEXCOORD1;
			};

			v2f vert(appdata_t v) {
				v2f o;
				float3 viewPos = mul(UNITY_MATRIX_MV, v.vertex).xyz;
				float dist = length(viewPos);
				float nearF = saturate(dist / _FadeOutDistNear);
				float farF = 1.0 - saturate(max(dist - _FadeOutDistFar, 0.0) * 0.2);
				float nf = nearF * nearF;
				nf = nf * nf;
				nf = nf * nf;
				nf = nf * nf;
				nf = nf * (farF * farF);
				float3 p = v.vertex.xyz - v.normal * saturate(1.0 - nf) * v.color.a * _ContractionAmount;
				o.pos = UnityObjectToClipPos(float4(p, 1.0));
				o.uv = v.texcoord;
				o.color = nf * v.color * _Multiplier;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				return tex2D(_MainTex, i.uv) * i.color;
			}
			ENDCG
		}
	}
	Fallback Off
}
