// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
Shader "Hidden/UE/Mount/Mount_Android" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_ChannelMap ("Chanelmap,r for reflect, g for highLight", 2D) = "black" {}
		_ChannelTex ("ChanelTex,r for reflect, g for highLight", 2D) = "black" {}
		_ReflectMap ("Reflectmap", 2D) = "black" {}
		_highLightMap ("highlight", 2D) = "black" {}
		_highLightFactor ("highlight factor", Range(0, 5)) = 1
		_highLightAniSpeed ("highlight Ani Speed", Range(0, 2)) = 0.8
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
			sampler2D _ChannelMap;
			sampler2D _ChannelTex;
			sampler2D _ReflectMap;
			sampler2D _highLightMap;
			sampler2D _AlphaTex;
			float _highLightFactor;
			float _highLightAniSpeed;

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
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.texcoord;
				float3 worldN = normalize(mul((float3x3)unity_ObjectToWorld, v.normal));
				float3 viewDir = normalize(_WorldSpaceCameraPos - mul(unity_ObjectToWorld, v.vertex).xyz);
				float3 I = -viewDir;
				o.refl = I - 2.0 * dot(worldN, I) * worldN;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 mainTex = tex2D(_MainTex, i.uv);
				if (tex2D(_AlphaTex, i.uv).r <= 0.1) discard;
				fixed4 ch = max(tex2D(_ChannelMap, i.uv), tex2D(_ChannelTex, i.uv));
				float hlAni = saturate(sin(_Time.w) + _highLightAniSpeed);
				fixed4 c;
				// reflect map is sampled with the world reflection vector (not with UV) - weight from channel R,
				// highlight from channel G
				c.rgb = mainTex.rgb + tex2D(_ReflectMap, normalize(i.refl).xz).rgb * ch.r
					+ tex2D(_highLightMap, i.uv).rgb * ch.g * (hlAni * _highLightFactor);
				c.a = 0.0;
				return c;
			}
			ENDCG
		}
	}
	Fallback Off
}
