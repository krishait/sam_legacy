Shader "UE/MobileDissolveSpecular" {
	Properties {
		_DissolvePower ("Dissolve Power", Range(0.65, -0.5)) = 0.2
		_DissolveEmissionColor ("Dissolve Emission Color", Vector) = (1,1,1,1)
		_Shininess ("Shininess", Range(0.01, 1)) = 0.02
		_SpecularColor ("Specular Color", Vector) = (1,1,1,1)
		_MainTex ("Main Texture", 2D) = "white" {}
		_DissolveTex ("Dissolve Texture", 2D) = "white" {}
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 200
		Cull Off

		CGPROGRAM
		#pragma surface surf BlinnPhong

		sampler2D _MainTex;
		sampler2D _DissolveTex;
		fixed4 _DissolveEmissionColor;
		fixed4 _SpecularColor;
		half _Shininess;
		half _DissolvePower;

		struct Input {
			float2 uv_MainTex;
			float2 uv_DissolveTex;
		};

		void surf (Input IN, inout SurfaceOutput o) {
			half dissolve = tex2D(_DissolveTex, IN.uv_DissolveTex).r;
			clip(dissolve - _DissolvePower);

			fixed4 c = tex2D(_MainTex, IN.uv_MainTex);
			o.Albedo = c.rgb;
			o.Gloss = c.a;
			o.Specular = _Shininess;
			o.Alpha = c.a;

			half border = dissolve - _DissolvePower;
			if (border < 0.05) {
				o.Emission = _DissolveEmissionColor.rgb;
			}
		}
		ENDCG
	}
	Fallback "Specular"
}
