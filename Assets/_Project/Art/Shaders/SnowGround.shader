// Ground blend driven by the authoritative heat mask (ART recipes §4).
// _EmberHeatMask: R8 thaw 0..1 over the world rect; outside the map is frozen.
Shader "LastEmber/SnowGround"
{
	Properties
	{
		_SnowColor ("Snow", Color) = (0.86, 0.91, 0.98, 1)
		_SnowShade ("Snow shade", Color) = (0.70, 0.79, 0.92, 1)
		_GrassColor ("Grass", Color) = (0.36, 0.55, 0.27, 1)
		_SoilColor ("Soil", Color) = (0.51, 0.44, 0.36, 1)
		_FrostColor ("Frost edge", Color) = (0.62, 0.86, 1.0, 1)
		_NoiseScale ("Noise scale", Float) = 0.35
	}
	SubShader
	{
		Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

		Pass
		{
			Name "ForwardLit"
			Tags { "LightMode" = "UniversalForward" }

			HLSLPROGRAM
			#pragma vertex Vert
			#pragma fragment Frag
			#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
			#pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
			#pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
			#pragma multi_compile _ _CLUSTER_LIGHT_LOOP
			#pragma multi_compile_fog

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

			#include "EmberHeatMask.hlsl"

			CBUFFER_START(UnityPerMaterial)
				half4 _SnowColor;
				half4 _SnowShade;
				half4 _GrassColor;
				half4 _SoilColor;
				half4 _FrostColor;
				float _NoiseScale;
			CBUFFER_END

			struct Attributes
			{
				float4 positionOS : POSITION;
				float3 normalOS : NORMAL;
			};

			struct Varyings
			{
				float4 positionCS : SV_POSITION;
				float3 positionWS : TEXCOORD0;
				half3 normalWS : TEXCOORD1;
				half fogFactor : TEXCOORD2;
			};

			float Hash(float2 p)
			{
				p = frac(p * float2(123.34, 456.21));
				p += dot(p, p + 45.32);
				return frac(p.x * p.y);
			}

			float ValueNoise(float2 p)
			{
				float2 i = floor(p);
				float2 f = frac(p);
				f = f * f * (3.0 - 2.0 * f);
				float a = Hash(i);
				float b = Hash(i + float2(1, 0));
				float c = Hash(i + float2(0, 1));
				float d = Hash(i + float2(1, 1));
				return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
			}

			Varyings Vert(Attributes input)
			{
				Varyings output;
				VertexPositionInputs positions = GetVertexPositionInputs(input.positionOS.xyz);
				output.positionCS = positions.positionCS;
				output.positionWS = positions.positionWS;
				output.normalWS = TransformObjectToWorldNormal(input.normalOS);
				output.fogFactor = ComputeFogFactor(positions.positionCS.z);
				return output;
			}

			half4 Frag(Varyings input) : SV_Target
			{
				float2 worldXZ = input.positionWS.xz;
				float2 noiseXZ = worldXZ * _NoiseScale;
				float n = ValueNoise(noiseXZ);
				float n2 = ValueNoise(noiseXZ * 3.7 + 17.0);
				float thaw = SampleEmberThaw(worldXZ);
				// Break up the visual edge within the transition band. Heat and resource rules use the original field.
				float breakUp = (n - 0.5) * 0.92 + (n2 - 0.5) * 0.46;
				float edge = saturate(thaw + breakUp * (4.0 * thaw * (1.0 - thaw)));
				float melt = smoothstep(0.23, 0.72, edge);
				float wet = smoothstep(0.25, 0.54, edge) * (1.0 - smoothstep(0.58, 0.86, edge));

				half3 snow = lerp(_SnowShade.rgb, _SnowColor.rgb, saturate(n * 0.65 + n2 * 0.25 + 0.22));
				half3 grass = lerp(_SoilColor.rgb, _GrassColor.rgb, saturate(0.46 + n * 0.40 + n2 * 0.22));
				half3 albedo = lerp(snow, grass, melt) * (1.0 - wet * 0.16);
				float frost = smoothstep(0.10, 0.35, edge) * (1.0 - smoothstep(0.35, 0.58, edge));
				albedo = lerp(albedo, _FrostColor.rgb, frost * 0.10);

				float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
				Light mainLight = GetMainLight(shadowCoord);
				half3 normal = normalize(input.normalWS);
				half ndl = saturate(dot(normal, mainLight.direction));
				half3 lighting = mainLight.color * (ndl * mainLight.shadowAttenuation * mainLight.distanceAttenuation);
				lighting += SampleSH(normal);
				half3 shine = 0;

				#if defined(_ADDITIONAL_LIGHTS)
				half3 viewDirection = GetWorldSpaceNormalizeViewDir(input.positionWS);
				uint count = GetAdditionalLightsCount();
				InputData inputData = (InputData)0;
				inputData.positionWS = input.positionWS;
				inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
				LIGHT_LOOP_BEGIN(count)
					Light light = GetAdditionalLight(lightIndex, input.positionWS);
					half3 incident = light.color * light.distanceAttenuation * saturate(dot(normal, light.direction));
					lighting += incident;
					half3 halfway = SafeNormalize(light.direction + viewDirection);
					shine += incident * pow(saturate(dot(normal, halfway)), 18.0h);
				LIGHT_LOOP_END
				#endif

				half3 color = albedo * lighting + shine * (wet * 0.24);
				color = MixFog(color, input.fogFactor);
				return half4(color, 1);
			}
			ENDHLSL
		}

		Pass
		{
			Name "DepthOnly"
			Tags { "LightMode" = "DepthOnly" }
			ZWrite On
			ColorMask R

			HLSLPROGRAM
			#pragma vertex Vert
			#pragma fragment Frag
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

			float4 Vert(float4 positionOS : POSITION) : SV_POSITION
			{
				return TransformObjectToHClip(positionOS.xyz);
			}

			half Frag() : SV_Target
			{
				return 0;
			}
			ENDHLSL
		}
	}
}
