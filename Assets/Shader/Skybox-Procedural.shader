Shader "Skybox/Procedural"
{
	Properties
	{
		[KeywordEnum(None, Simple, High Quality)] _SunDisk ("Sun", Float) = 2
		_SunSize ("Sun Size", Range(0,1)) = 0.04
		_AtmosphereThickness ("Atmosphere Thickness", Range(0,5)) = 1.0
		_SkyTint ("Sky Tint", Color) = (0.5,0.5,0.5,1)
		_GroundColor ("Ground", Color) = (0.369,0.349,0.341,1)
		_Exposure ("Exposure", Range(0,8)) = 1.3
	}

	SubShader
	{
		Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
		Cull Off
		ZWrite Off

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"

			struct appdata
			{
				float4 vertex : POSITION;
			};

			struct v2f
			{
				float4 pos : SV_POSITION;
				float3 dir : TEXCOORD0;
			};

			fixed4 _SkyTint;
			fixed4 _GroundColor;
			half _Exposure;
			half _AtmosphereThickness;
			half _SunSize;
			half _SunDisk;

			v2f vert (appdata v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.dir = v.vertex.xyz;
				return o;
			}

			fixed4 frag (v2f i) : SV_Target
			{
				float3 dir = normalize(i.dir);
				float up = dir.y;

				// Simple gradient sky: horizon tint -> zenith, ground below.
				float t = saturate(up);
				fixed3 sky = lerp(_SkyTint.rgb, _SkyTint.rgb * 0.35, pow(t, 0.5));
				fixed3 ground = _GroundColor.rgb;
				fixed3 col = lerp(ground, sky, saturate(up * 8.0 + 0.5));

				// Sun disk
				if (_SunDisk > 0.5)
				{
					float3 sunDir = normalize(_WorldSpaceLightPos0.xyz);
					float d = dot(dir, sunDir);
					float sun = smoothstep(1.0 - _SunSize, 1.0, d);
					col += sun * fixed3(1.0, 0.95, 0.8) * 2.0;
				}

				col *= _Exposure;
				return fixed4(col, 1.0);
			}
			ENDCG
		}
	}
	Fallback Off
}
