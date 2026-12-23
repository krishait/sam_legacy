// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
Shader "Hidden/UE/Wing/Wing_2_blend_Android" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_ChannelMap ("Chanelmap,r for reflect, g for highLight, b for tex add", 2D) = "white" {}
		_ReflectMap ("Reflectmap", 2D) = "white" {}
		_addMap ("uv ani map", 2D) = "black" {}
		_speedX ("speed x", Range(-2, 2)) = 1
		_speedY ("speed y", Range(-2, 2)) = 1
		_addFactor ("add Factor", Range(0, 5)) = 1
		_alpha ("Alpha multiply", Range(0, 1)) = 1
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
			sampler2D _addMap;
			float4 _addMap_ST;
			float _speedX;
			float _speedY;
			float _addFactor;
			float _alpha;

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 texcoord : TEXCOORD0;
			};
			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 refl : TEXCOORD1;
				float2 uvAdd : TEXCOORD2;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.texcoord;
				o.uvAdd = v.texcoord * _addMap_ST.xy + _addMap_ST.zw + frac(float2(_speedX, _speedY) * _Time.y);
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
				c.rgb = mainTex.rgb + tex2D(_ReflectMap, normalize(i.refl).xz).rgb * ch.r
					+ (tex2D(_addMap, i.uvAdd) * ch.b * _addFactor).rgb;
				c.a = _alpha * mainTex.a;
				return c;
			}
			ENDCG
		}
	}
	Fallback Off
}
