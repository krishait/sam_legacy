// Claude 2026-11-04: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle):
// tex * (2 * lightmap) + reflection map (looked up by the tangent-space reflected view dir .xz,
// bent by the normal map) * channel map R. Alpha <= 0.1 is cut.
Shader "UE/Scene/After lightMap/Scene_after_lightmap_crystal" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_ChannelMap ("Chanelmap", 2D) = "white" {}
		_ReflectMap ("Reflectmap", 2D) = "black" {}
		_NormalMap ("Normalmap", 2D) = "black" {}
	}
	SubShader {
		Tags { "IgnoreProjector"="True" "Queue"="Geometry" "RenderType"="Opaque" }
		LOD 200
		Pass {
			Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#include "UnityCG.cginc"
			#include "UELightmapDecode.cginc"

			sampler2D _MainTex;
			sampler2D _ChannelMap;
			sampler2D _ReflectMap;
			sampler2D _NormalMap;

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float4 tangent : TANGENT;
				float2 texcoord : TEXCOORD0;
				float2 texcoord1 : TEXCOORD1;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float2 lmap : TEXCOORD1;
				half3 viewTS : TEXCOORD2;
				UNITY_FOG_COORDS(3)
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.texcoord;
				o.lmap = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
				float3 n = normalize(v.normal);
				float3 t = normalize(v.tangent.xyz);
				float3 b = cross(n, t) * v.tangent.w;
				float3 objView = normalize(mul(unity_WorldToObject, float4(_WorldSpaceCameraPos, 1.0)).xyz - v.vertex.xyz);
				o.viewTS = float3(dot(v.tangent.xyz, objView), dot(b, objView), dot(v.normal, objView));
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 tex = tex2D(_MainTex, i.uv);
				if (tex.a <= 0.1) discard;
				half3 c = tex.rgb * UEDecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, i.lmap));
				half3 n = normalize(tex2D(_NormalMap, i.uv).xyz * 2.0 - 1.0);
				half3 I = -normalize(i.viewTS);
				half3 r = I - 2.0 * dot(n, I) * n;
				c += tex2D(_ReflectMap, r.xz).rgb * tex2D(_ChannelMap, i.uv).r;
				fixed4 col = fixed4(c, 0.0);
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
