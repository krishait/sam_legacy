// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
Shader "Hidden/UE/Wing/Wing_Android" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_ChannelMap ("Chanelmap,r for reflect, g for highLight, b for tex add", 2D) = "white" {}
		_ReflectMap ("Reflectmap", 2D) = "white" {}
		_highLightMap ("highlight map", 2D) = "black" {}
		_highLightFactor ("highlight factor", Range(0, 5)) = 1
		_highLightAniSpeed ("highlight Ani Speed", Range(0, 2)) = 0.8
		_alpha ("Alpha multiply", Range(0, 1)) = 1
		_effectMap ("Effect (RGB)", 2D) = "black" {}
		_NoiseTex ("Distort Texture (RG)", 2D) = "white" {}
		_tintColor ("Tint Color", Color) = (0,0,0,0)
		_weaponTintColor ("Weapon tint Color", Vector) = (0,0,0,0)
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		LOD 200
		Pass {
			Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite On
			Cull Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			sampler2D _ChannelMap;
			sampler2D _ReflectMap;
			sampler2D _AlphaTex;
			sampler2D _highLightMap;
			sampler2D _effectMap;
			sampler2D _NoiseTex;
			float _highLightFactor;
			float _highLightAniSpeed;
			float _alpha;
			fixed4 _tintColor;
			fixed4 _weaponTintColor;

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
				fixed4 ch = tex2D(_ChannelMap, i.uv);
				fixed4 c;
				fixed3 wTint = dot(_weaponTintColor.rgb, _weaponTintColor.rgb) > 0.001 ? (_weaponTintColor.rgb * 2.0) : fixed3(1.0, 1.0, 1.0);
				c.rgb = (mainTex.rgb * wTint) + tex2D(_ReflectMap, normalize(i.refl).xz).rgb * ch.r
					+ tex2D(_highLightMap, i.uv).rgb * ch.g * (saturate(sin(_Time.w) + _highLightAniSpeed) * _highLightFactor);
				c.rgb += tex2D(_effectMap, i.uv).rgb * _tintColor.rgb;
				c.a = _alpha;
				return c;
			}
			ENDCG
		}
	}
	Fallback Off
}
