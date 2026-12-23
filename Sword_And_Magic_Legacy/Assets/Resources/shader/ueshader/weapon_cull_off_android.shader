Shader "Hidden/UE/Weapon/Weapon_cull_off_Android" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_Cutoff ("Alpha cutoff", Range(0, 1)) = 0
		_ChannelMap ("Chanelmap", 2D) = "black" {}
		_ReflectMap ("Reflectmap", 2D) = "black" {}
		_effectMap ("Effect (RGB)", 2D) = "black" {}
		_weaponTintColor ("Weapon tint Color", Vector) = (0.5,0.5,0.5,1)
		_NoiseTex ("Distort Texture (RG)", 2D) = "white" {}
		_tintColor ("Tint Color", Color) = (0.5,0.5,0.5,1)
		_HeatTime ("Heat Time", Float) = 0
		_ForceX ("Strength X", Range(0, 1)) = 0.1
		_ForceY ("Strength Y", Range(0, 1)) = 0.1
		_ScrollX ("Base layer Scroll speed X", Float) = 0
		_ScrollY ("Base layer Scroll speed Y", Float) = 0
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
			sampler2D _AlphaTex;
			float _Cutoff;
			sampler2D _ChannelMap;
			sampler2D _ReflectMap;
			sampler2D _effectMap;
			float4 _effectMap_ST;
			sampler2D _NoiseTex;
			float4 _NoiseTex_ST;
			fixed4 _weaponTintColor;
			fixed4 _tintColor;
			float _HeatTime, _ForceX, _ForceY, _ScrollX, _ScrollY;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float2 uvEffect : TEXCOORD1;
				float2 uvNoise : TEXCOORD2;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.uvEffect = TRANSFORM_TEX(v.texcoord, _effectMap) + float2(_ScrollX, _ScrollY) * _Time.y;
				o.uvNoise = TRANSFORM_TEX(v.texcoord, _NoiseTex) + float2(_HeatTime, _HeatTime) * _Time.x;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 col = tex2D(_MainTex, i.uv);
				fixed3 wTint = dot(_weaponTintColor.rgb, _weaponTintColor.rgb) > 0.001 ? (_weaponTintColor.rgb * 2.0) : fixed3(1.0, 1.0, 1.0);
				col.rgb *= wTint;

				if (_Cutoff > 0.05) {
					fixed alpha = min(col.a, tex2D(_AlphaTex, i.uv).r);
					clip(alpha - _Cutoff);
				}

				fixed4 ch = tex2D(_ChannelMap, i.uv);
				fixed4 refl = tex2D(_ReflectMap, i.uv);

				fixed4 noise = tex2D(_NoiseTex, i.uvNoise);
				float2 distUV = i.uvEffect + (noise.rg * 2.0 - 1.0) * float2(_ForceX, _ForceY);
				fixed4 eff = tex2D(_effectMap, distUV) * _tintColor;

				col.rgb += refl.rgb * ch.g + eff.rgb;
				// Claude: original GLES shader writes alpha 0 (UI portrait RT uses inverted alpha: a=1 means transparent).
				return fixed4(col.rgb, 0.0);
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
