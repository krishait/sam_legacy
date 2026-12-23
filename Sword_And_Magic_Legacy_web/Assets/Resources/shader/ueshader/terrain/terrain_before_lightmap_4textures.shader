Shader "UE/Terrain/Before LightMap/4Textures" {
	Properties {
		_Splat0 ("Layer 1", 2D) = "white" {}
		_Splat1 ("Layer 2", 2D) = "white" {}
		_Splat2 ("Layer 3", 2D) = "white" {}
		_Splat3 ("Layer 4", 2D) = "white" {}
		_Control ("Control (RGBA)", 2D) = "white" {}
		_LightScale ("Light Scale", Range(0.5, 4)) = 1
		_TerrainBounds ("Terrain Bounds (MinX, MinZ, SizeX, SizeZ)", Vector) = (-192, -256, 384, 512)
	}
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		LOD 200

		Pass {
			Tags { "LightMode"="ForwardBase" }
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#pragma multi_compile_fwdbase
			#include "UnityCG.cginc"
			#include "Lighting.cginc"

			sampler2D _Control;
			sampler2D _Splat0;
			sampler2D _Splat1;
			sampler2D _Splat2;
			sampler2D _Splat3;

			float4 _Control_ST;
			float4 _Splat0_ST;
			float4 _Splat1_ST;
			float4 _Splat2_ST;
			float4 _Splat3_ST;
			float _LightScale;
			float4 _TerrainBounds;

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 worldNormal : TEXCOORD1;
				UNITY_FOG_COORDS(2)
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				float2 worldUV = (_TerrainBounds.z > 0.001 && _TerrainBounds.w > 0.001)
					? ((worldPos.xz - _TerrainBounds.xy) / _TerrainBounds.zw)
					: v.texcoord;
				o.uv = worldUV;
				float3 n = length(v.normal) > 0.1 ? v.normal : float3(0, 1, 0);
				o.worldNormal = UnityObjectToWorldNormal(n);
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				float2 uv_control = i.uv * _Control_ST.xy + _Control_ST.zw;
				float2 uv_splat0 = i.uv * _Splat0_ST.xy + _Splat0_ST.zw;
				float2 uv_splat1 = i.uv * _Splat1_ST.xy + _Splat1_ST.zw;
				float2 uv_splat2 = i.uv * _Splat2_ST.xy + _Splat2_ST.zw;
				float2 uv_splat3 = i.uv * _Splat3_ST.xy + _Splat3_ST.zw;

				fixed4 ctrl = tex2D(_Control, uv_control);
				fixed4 s0 = tex2D(_Splat0, uv_splat0);
				fixed4 s1 = tex2D(_Splat1, uv_splat1);
				fixed4 s2 = tex2D(_Splat2, uv_splat2);
				fixed4 s3 = tex2D(_Splat3, uv_splat3);

				half total = ctrl.r + ctrl.g + ctrl.b + ctrl.a;
				fixed4 col;
				if (total > 0.01) {
					col = (ctrl.r * s0 + ctrl.g * s1 + ctrl.b * s2 + ctrl.a * s3) / total;
				} else {
					col = s0;
				}

				float3 normal = normalize(i.worldNormal);
				float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
				half NdotL = max(0.0, dot(normal, lightDir));
				half diff = NdotL * 0.6 + 0.4;
				fixed3 sunColor = _LightColor0.rgb;
				fixed3 ambient = UNITY_LIGHTMODEL_AMBIENT.rgb;
				fixed3 lighting = sunColor * diff + ambient;
				lighting = max(lighting, fixed3(0.85, 0.75, 0.55));
				col.rgb *= lighting * (_LightScale > 0.01 ? _LightScale : 1.0);

				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
