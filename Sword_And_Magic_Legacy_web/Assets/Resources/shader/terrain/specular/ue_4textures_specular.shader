Shader "UEShaders/Terrain/Specular/4Textures" {
	Properties {
		_SpecColor ("Specular Color", Vector) = (1,1,1,1)
		_ShininessL0 ("Layer1Shininess", Range(0.03, 1)) = 0.078125
		_Splat0 ("Layer 1", 2D) = "white" {}
		_ShininessL1 ("Layer2Shininess", Range(0.03, 1)) = 0.078125
		_Splat1 ("Layer 2", 2D) = "white" {}
		_ShininessL2 ("Layer3Shininess", Range(0.03, 1)) = 0.078125
		_Splat2 ("Layer 3", 2D) = "white" {}
		_ShininessL3 ("Layer4Shininess", Range(0.03, 1)) = 0.078125
		_Splat3 ("Layer 4", 2D) = "white" {}
		_Control ("Control (RGBA)", 2D) = "white" {}
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300

		CGPROGRAM
		#pragma surface surf BlinnPhong
		#pragma target 3.5

		sampler2D _Splat0, _Splat1, _Splat2, _Splat3;
		sampler2D _Control;
		half _ShininessL0, _ShininessL1, _ShininessL2, _ShininessL3;

		struct Input {
			float2 uv_Control;
			float2 uv_Splat0;
			float2 uv_Splat1;
			float2 uv_Splat2;
			float2 uv_Splat3;
		};

		void surf (Input IN, inout SurfaceOutput o) {
			fixed4 splat_control = tex2D(_Control, IN.uv_Control);
			fixed4 col = splat_control.r * tex2D(_Splat0, IN.uv_Splat0);
			col += splat_control.g * tex2D(_Splat1, IN.uv_Splat1);
			col += splat_control.b * tex2D(_Splat2, IN.uv_Splat2);
			col += splat_control.a * tex2D(_Splat3, IN.uv_Splat3);
			o.Albedo = col.rgb;
			o.Gloss = col.a;
			o.Specular = splat_control.r * _ShininessL0 + splat_control.g * _ShininessL1 + splat_control.b * _ShininessL2 + splat_control.a * _ShininessL3;
			o.Alpha = 0.0;
		}
		ENDCG
	}
	Fallback "Specular"
}
