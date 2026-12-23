// Claude 2026-11-08: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
// Camera-following point light in tangent space, normal-mapped Blinn spec (ChannelMap G), rim,
// reflection map looked up by the reflected view dir (ChannelMap R), Cull Back. Alpha = _glowColor.
Shader "Hidden/UE/Character/Player_Normal_pointLight_Android" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_Cutoff ("Alpha cutoff (unused, original cuts at 0.1)", Range(0, 1)) = 0.5
		_ChannelMap ("Chanelmap", 2D) = "white" {}
		_ReflectMap ("Reflectmap", 2D) = "black" {}
		_NormalMap ("NormalMap", 2D) = "bump" {}
		_lightParam ("radius offsetX offsetY offsetZ", Vector) = (3,1,0,0)
		_flashColor ("flash Color", Color) = (1,1,1,1)
		_SpecColor ("SpecColor Color", Color) = (0.5,0.5,0.5,1)
		_RimColor ("Rim Color", Color) = (0.5,0.5,0.5,1)
		_RimPower ("Rim Power", Range(0.5, 5)) = 3.0
		_ambientFactor ("ambient factor", Range(0, 1)) = 0.1
		_shineness ("Spec pow", Float) = 10.0
		_glowColor ("Glow Color", Range(0, 1)) = 0.0
		_flash ("flash factor", Range(0, 1)) = 0.0
	}
	SubShader {
		Tags { "IgnoreProjector"="True" "Queue"="Geometry" "RenderType"="Opaque" }
		LOD 200
		Pass {
			Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			sampler2D _AlphaTex;
			sampler2D _ChannelMap;
			sampler2D _ReflectMap;
			sampler2D _NormalMap;
			float4 _lightParam;
			float4 _flashColor;
			float4 _SpecColor;
			float4 _RimColor;
			float _RimPower;
			float _ambientFactor;
			float _shineness;
			float _glowColor;
			float _flash;

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float4 tangent : TANGENT;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				half3 lightTS : TEXCOORD1;
				half3 viewTS : TEXCOORD2;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.texcoord;
				// tangent basis rows: T, cross(N, T) * w, N (object space, as in the original)
				float3 b = cross(normalize(v.normal), normalize(v.tangent.xyz)) * v.tangent.w;
				float3 camObj = mul(unity_WorldToObject, float4(_WorldSpaceCameraPos, 1.0)).xyz;
				// point light that follows the camera: radius _lightParam.x, offset _lightParam.yzw
				float3 lightPos = normalize(camObj - _lightParam.yzw) * _lightParam.x;
				float3 l = normalize(lightPos - v.vertex.xyz);
				float3 e = normalize(camObj - v.vertex.xyz);
				o.lightTS = float3(dot(v.tangent.xyz, l), dot(b, l), dot(v.normal, l));
				o.viewTS = float3(dot(v.tangent.xyz, e), dot(b, e), dot(v.normal, e));
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 tex = tex2D(_MainTex, i.uv);
				// PC textures keep alpha in _MainTex, Android ones in _AlphaTex (default white): original cuts at 0.1
				if (min(tex.a, tex2D(_AlphaTex, i.uv).r) <= 0.1) discard;
				fixed4 ch = tex2D(_ChannelMap, i.uv);
				half3 n = normalize(UnpackNormal(tex2D(_NormalMap, i.uv)));
				half3 V = normalize(i.viewTS);
				half3 L = normalize(i.lightTS);
				half rim = pow(1.0 - saturate(dot(n, V)), _RimPower);
				half spec = pow(saturate(dot(n, normalize(L + V))), _shineness);
				half3 I = -V;
				// sphere-map style reflection: reflected view dir (tangent space) .xz looks up the reflect texture
				half3 refl = tex2D(_ReflectMap, (I - 2.0 * dot(n, I) * n).xz).rgb;
				half3 c = _ambientFactor * tex.rgb + max(0.0, dot(n, L)) * tex.rgb
					+ _SpecColor.rgb * spec * ch.g + _RimColor.rgb * rim
					+ refl * ch.r + _flashColor.rgb * _flash;
				return fixed4(c, _glowColor);
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
