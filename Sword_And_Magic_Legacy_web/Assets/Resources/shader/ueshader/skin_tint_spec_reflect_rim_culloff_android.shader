// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
// Opaque, Cull Back (the reconstruction used Cull Off, which showed the inner layer of double-layer cloth on the outside).
// colour = main + reflectMap(reflected view dir .xz) * channel.r + flashColor * flash
Shader "Hidden/UE/Character/Player_Android" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_ChannelMap ("Chanelmap,r for reflect", 2D) = "white" {}
		_ReflectMap ("Reflectmap", 2D) = "white" {}
		_flashColor ("flash Color", Color) = (0.5,0.5,0.5,1)
		_flash ("flash factor", Range(0, 1)) = 0
	}
	SubShader {
		Tags { "Queue"="Geometry" "IgnoreProjector"="True" "RenderType"="Opaque" }
		LOD 200
		Pass {
			Tags { "Queue"="Geometry" "IgnoreProjector"="True" "RenderType"="Opaque" }
			Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			sampler2D _AlphaTex;
			sampler2D _ChannelMap;
			sampler2D _ReflectMap;
			float4 _flashColor;
			float _flash;

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 refl : TEXCOORD1;
			};

			v2f vert(appdata_t v) {
				v2f o;
				float3 n = normalize(mul((float3x3)unity_ObjectToWorld, v.normal));
				float3 viewDir = normalize(_WorldSpaceCameraPos - mul(unity_ObjectToWorld, v.vertex).xyz);
				float3 I = -viewDir;
				o.refl = I - 2.0 * dot(n, I) * n;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.texcoord;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 main = tex2D(_MainTex, i.uv);
				if (tex2D(_AlphaTex, i.uv).r <= 0.1) discard;
				fixed4 ch = tex2D(_ChannelMap, i.uv);
				fixed4 r = tex2D(_ReflectMap, normalize(i.refl).xz);
				return fixed4(main.rgb + r.rgb * ch.r + _flashColor.rgb * _flash, 0.0);
			}
			ENDCG
		}
	}
	Fallback Off
}
