// Claude: faithful port of the original Sword&Magic GLES shader (21001_220_346 shader.bundle).
Shader "Hidden/UE/Program/Monster Gold or Silver_Android" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha ", 2D) = "white" {}
		_MatCap ("_MatCap", 2D) = "black" {}
		_AddFactor ("Add factor", Range(0, 1)) = 1
		_flashFactor ("Flash factor", Range(0, 2)) = 1
		_flashSpeed ("Flash speed", Range(1, 5)) = 1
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
			sampler2D _MatCap;
			sampler2D _AlphaTex;
			float _AddFactor;
			float _flashFactor;
			float _flashSpeed;

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 texcoord : TEXCOORD0;
			};
			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float2 cap : TEXCOORD1;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.texcoord;
				float2 capCoord;
				capCoord.x = dot(UNITY_MATRIX_IT_MV[0].xyz, v.normal);
				capCoord.y = dot(UNITY_MATRIX_IT_MV[1].xyz, v.normal);
				o.cap = capCoord * 0.5 + 0.5;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 mainTex = tex2D(_MainTex, i.uv);
				if (tex2D(_AlphaTex, i.uv).r <= 0.1) discard;
				float flash = saturate(sin(_Time.z * _flashSpeed) + _flashFactor);
				fixed4 c = mainTex + tex2D(_MatCap, i.cap) * _AddFactor * flash;
				return fixed4(c.rgb, 0.0);
			}
			ENDCG
		}
	}
	Fallback Off
}
