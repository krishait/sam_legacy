// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
Shader "Hidden/UE/Wing/Wing_normal_Android" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_ChannelMap ("Chanelmap,only use r for reflect", 2D) = "white" {}
		_ReflectMap ("Reflectmap", 2D) = "black" {}
		_NormalMap ("Normalmap", 2D) = "black" {}
		_lightParam ("radius offsetX offsetY offsetZ", Vector) = (3,1,0,0)
		_RimColor ("Rim Color ", Color) = (0.5,0.5,0.5,1)
		_RimPower ("Rim Power", Range(0.5, 5)) = 3
		_ambientFactor ("ambient factor", Range(0, 1)) = 0.1
		_alpha ("Alpha multiply", Range(0, 1)) = 1
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		LOD 300
		Pass {
			Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite On
			Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			sampler2D _ChannelMap;
			sampler2D _ReflectMap;
			sampler2D _NormalMap;
			sampler2D _AlphaTex;
			float4 _lightParam;
			float _ambientFactor;
			float4 _RimColor;
			float _RimPower;
			float _alpha;

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float4 tangent : TANGENT;
				float2 texcoord : TEXCOORD0;
			};
			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 lightDirTan : TEXCOORD1;
				float3 viewDirTan : TEXCOORD2;
			};

			v2f vert(appdata_t v) {
				v2f o;
				// The wing meshes have no tangents (the original 5.6 bundles neither). On GLES the missing TANGENT
				// attribute reads as (0,0,0,1), so the original tangent frame collapsed to the normal axis only
				// (L and V become (0,0,dot(n,dir))). Unity on D3D/Vulkan feeds a non-zero default tangent instead,
				// which made the reflect term sample the bright centre of _ReflectMap and turned the wings pale yellow.
				// Reproduce the GLES result explicitly.
				float3x3 tbn = float3x3(float3(0.0, 0.0, 0.0), float3(0.0, 0.0, 0.0), v.normal);
				float3 camObj = mul(unity_WorldToObject, float4(_WorldSpaceCameraPos, 1.0)).xyz;
				// light sits on the camera side of the model at distance _lightParam.x, shifted by _lightParam.yzw
				float3 lightPos = normalize(camObj - _lightParam.yzw) * _lightParam.x;
				o.lightDirTan = mul(tbn, normalize(lightPos - v.vertex.xyz));
				o.viewDirTan = mul(tbn, normalize(camObj - v.vertex.xyz));
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.texcoord;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 mainTex = tex2D(_MainTex, i.uv);
				if (tex2D(_AlphaTex, i.uv).r <= 0.1) discard;
				float3 N = normalize(tex2D(_NormalMap, i.uv).rgb * 2.0 - 1.0);
				float3 V = normalize(i.viewDirTan);
				float rim = pow(1.0 - saturate(dot(N, V)), _RimPower);
				float3 I = -V;
				float3 R = I - 2.0 * dot(N, I) * N;
				fixed4 c;
				c.rgb = _ambientFactor * mainTex.rgb
					+ max(0.0, dot(N, normalize(i.lightDirTan))) * mainTex.rgb
					+ _RimColor.rgb * rim
					+ tex2D(_ReflectMap, R.xz).rgb * tex2D(_ChannelMap, i.uv).r;
				c.a = _alpha;
				return c;
			}
			ENDCG
		}
	}
	Fallback Off
}
