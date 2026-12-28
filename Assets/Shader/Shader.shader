Shader "Standard"
{
	Properties
	{
		_Color ("Color", Color) = (1,1,1,1)
		_MainTex ("Albedo", 2D) = "white" {}
		_Cutoff ("Alpha Cutoff", Range(0.0, 1.0)) = 0.5
		_Glossiness ("Smoothness", Range(0.0, 1.0)) = 0.5
		_GlossMapScale ("Smoothness Scale", Range(0.0, 1.0)) = 1.0
		[Enum(Metallic Alpha,0,Albedo Alpha,1)] _SmoothnessTextureChannel ("Smoothness texture channel", Float) = 0
		[Gamma] _Metallic ("Metallic", Range(0.0, 1.0)) = 0.0
		_MetallicGlossMap ("Metallic", 2D) = "white" {}
		[ToggleOff] _SpecularHighlights ("Specular Highlights", Float) = 1.0
		[ToggleOff] _GlossyReflections ("Glossy Reflections", Float) = 1.0
		_BumpScale ("Scale", Float) = 1.0
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_Parallax ("Height Scale", Range(0.005, 0.08)) = 0.02
		_ParallaxMap ("Height Map", 2D) = "black" {}
		_OcclusionStrength ("Strength", Range(0.0, 1.0)) = 1.0
		_OcclusionMap ("Occlusion", 2D) = "white" {}
		_EmissionColor ("Color", Color) = (0,0,0,1)
		_EmissionMap ("Emission", 2D) = "white" {}
		_DetailMask ("Detail Mask", 2D) = "white" {}
		_DetailAlbedoMap ("Detail Albedo x2", 2D) = "grey" {}
		_DetailNormalMapScale ("Scale", Float) = 1.0
		_DetailNormalMap ("Normal Map", 2D) = "bump" {}
		[Enum(UV0,0,UV1,1)] _UVSec ("UV Set for secondary textures", Float) = 0
		[HideInInspector] _Mode ("__mode", Float) = 0.0
		[HideInInspector] _SrcBlend ("__src", Float) = 1.0
		[HideInInspector] _DstBlend ("__dst", Float) = 0.0
		[HideInInspector] _ZWrite ("__zw", Float) = 1.0
	}

	SubShader
	{
		Tags { "RenderType"="Opaque" "PerformanceChecks"="False" }
		LOD 300

		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows
		#pragma target 3.0

		sampler2D _MainTex;
		sampler2D _MetallicGlossMap;
		sampler2D _BumpMap;
		sampler2D _OcclusionMap;
		sampler2D _EmissionMap;
		sampler2D _DetailAlbedoMap;
		sampler2D _DetailNormalMap;
		sampler2D _DetailMask;

		fixed4 _Color;
		fixed4 _EmissionColor;
		half _Glossiness;
		half _GlossMapScale;
		half _Metallic;
		half _BumpScale;
		half _OcclusionStrength;
		half _DetailNormalMapScale;
		half _UVSec;

		struct Input
		{
			float2 uv_MainTex;
			float2 uv2_MainTex;
			float2 uv_BumpMap;
			float2 uv_MetallicGlossMap;
			float2 uv_OcclusionMap;
			float2 uv_EmissionMap;
			float2 uv_DetailAlbedoMap;
			float2 uv_DetailNormalMap;
			float2 uv_DetailMask;
		};

		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			float2 uv = (_UVSec < 0.5) ? IN.uv_MainTex : IN.uv2_MainTex;
			fixed4 c = tex2D(_MainTex, uv) * _Color;
			o.Albedo = c.rgb;

			fixed4 mg = tex2D(_MetallicGlossMap, IN.uv_MetallicGlossMap);
			o.Metallic = _Metallic * mg.r;
			o.Smoothness = _Glossiness * mg.a * _GlossMapScale;

			o.Normal = UnpackScaleNormal(tex2D(_BumpMap, IN.uv_BumpMap), _BumpScale);
			o.Occlusion = lerp(1.0, tex2D(_OcclusionMap, IN.uv_OcclusionMap).g, _OcclusionStrength);
			o.Emission = tex2D(_EmissionMap, IN.uv_EmissionMap).rgb * _EmissionColor.rgb;
			o.Alpha = c.a;
		}
		ENDCG
	}

	Fallback "Diffuse"
}
