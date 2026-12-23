Shader "UEShaders/Terrain/Bump/4Textures" {
	Properties {
		_Splat0 ("Layer 1", 2D) = "white" {}
		_Splat1 ("Layer 2", 2D) = "white" {}
		_Splat2 ("Layer 3", 2D) = "white" {}
		_Splat3 ("Layer 4", 2D) = "white" {}
		_BumpSplat0 ("Layer1Normalmap", 2D) = "bump" {}
		_BumpSplat1 ("Layer2Normalmap", 2D) = "bump" {}
		_BumpSplat2 ("Layer3Normalmap", 2D) = "bump" {}
		_BumpSplat3 ("Layer4Normalmap", 2D) = "bump" {}
		_Control ("Control (RGBA)", 2D) = "white" {}
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300

		CGPROGRAM
		#pragma surface surf Lambert
		#pragma target 3.5

		sampler2D _Splat0, _Splat1, _Splat2, _Splat3;
		sampler2D _BumpSplat0, _BumpSplat1, _BumpSplat2, _BumpSplat3;
		sampler2D _Control;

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

			fixed3 n = splat_control.r * UnpackNormal(tex2D(_BumpSplat0, IN.uv_Splat0));
			n += splat_control.g * UnpackNormal(tex2D(_BumpSplat1, IN.uv_Splat1));
			n += splat_control.b * UnpackNormal(tex2D(_BumpSplat2, IN.uv_Splat2));
			n += splat_control.a * UnpackNormal(tex2D(_BumpSplat3, IN.uv_Splat3));
			o.Normal = normalize(n);
			o.Alpha = 0.0;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
