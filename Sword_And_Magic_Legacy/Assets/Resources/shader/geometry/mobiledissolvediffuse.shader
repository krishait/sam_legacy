Shader "UE/MobileDissolveDiffuse" {
	Properties {
		_DissolvePower ("Dissolve Power", Range(0.65, -0.5)) = 0.65
		_DissolveEmissionColor ("Dissolve Emission Color", Vector) = (1,1,1,1)
		_MainTex ("Main Texture", 2D) = "white" {}
		_DissolveTex ("Dissolve Texture", 2D) = "white" {}
		_Color ("Color", Vector) = (1,1,1,1)
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 200
		Cull Off

		CGPROGRAM
		#pragma surface surf Lambert

		sampler2D _MainTex;
		sampler2D _DissolveTex;
		fixed4 _Color;
		fixed4 _DissolveEmissionColor;
		half _DissolvePower;

		struct Input {
			float2 uv_MainTex;
			float2 uv_DissolveTex;
		};

		void surf (Input IN, inout SurfaceOutput o) {
			half dissolve = tex2D(_DissolveTex, IN.uv_DissolveTex).r;
			clip(dissolve - _DissolvePower);

			fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
			o.Albedo = c.rgb;
			o.Alpha = c.a;

			half border = dissolve - _DissolvePower;
			if (border < 0.05) {
				o.Emission = _DissolveEmissionColor.rgb;
			}
		}
		ENDCG
	}
	Fallback "Diffuse"
}
