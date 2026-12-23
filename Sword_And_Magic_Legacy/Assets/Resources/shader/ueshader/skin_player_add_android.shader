Shader "Hidden/UE/Character/Player_Add_Android" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
		_ChannelMap ("Chanelmap", 2D) = "black" {}
		_ReflectMap ("Reflectmap", 2D) = "white" {}
		_flashColor ("flash Color", Vector) = (0.5,0.5,0.5,1)
		_flash ("flash factor", Range(0, 1)) = 0
		_highLightMap ("HighLight Map", 2D) = "black" {}
		_highLightFactor ("HighLight Factor", Range(0, 2)) = 1
		_highLightAniSpeed ("HighLight Speed", Range(0, 10)) = 1
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 200
		Cull Off

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _ChannelMap;
			sampler2D _ReflectMap;
			sampler2D _highLightMap;
			float4 _highLightMap_ST;
			sampler2D _AlphaTex;
			float _Cutoff;
			fixed4 _flashColor;
			float _flash;
			float _highLightFactor;
			float _highLightAniSpeed;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float2 uvHL : TEXCOORD1;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.uvHL = TRANSFORM_TEX(v.texcoord, _highLightMap) + float2(0, _highLightAniSpeed * _Time.y);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 col = tex2D(_MainTex, i.uv);
				fixed alpha = min(col.a, tex2D(_AlphaTex, i.uv).r);
				fixed cutoff = _Cutoff > 0.01 ? _Cutoff : 0.5;
				clip(alpha - cutoff);

				fixed4 ch = tex2D(_ChannelMap, i.uv);
				fixed4 refl = tex2D(_ReflectMap, i.uv);
				fixed4 hl = tex2D(_highLightMap, i.uvHL);

				col.rgb += refl.rgb * ch.g + hl.rgb * _highLightFactor * ch.r;
				col.rgb = lerp(col.rgb, _flashColor.rgb, _flash);
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
