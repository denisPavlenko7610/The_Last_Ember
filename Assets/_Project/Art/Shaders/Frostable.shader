Shader "LE/Frostable"
{
	Properties
	{
		[MainTexture] _BaseMap ("Albedo", 2D) = "white" {}
		[MainColor] _BaseColor ("Color", Color) = (1, 1, 1, 1)
		_Smoothness ("Smoothness", Range(0, 1)) = 0.1
		[HideInInspector] _Metallic ("Metallic", Float) = 0
		[HideInInspector] _OcclusionStrength ("Occlusion strength", Float) = 1
		[HDR] _EmissionColor ("Emission", Color) = (0, 0, 0, 0)
		_EmissionMap ("Emission map", 2D) = "white" {}
		[HideInInspector] _Cull ("Cull", Float) = 2
	}
	SubShader
	{
		Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "UniversalMaterialType" = "Lit" }

		Pass
		{
			Name "ForwardLit"
			Tags { "LightMode" = "UniversalForwardOnly" }
			Cull [_Cull]

			HLSLPROGRAM
			#pragma target 3.0
			#pragma vertex LitPassVertex
			#pragma fragment LitPassFragment
			#pragma shader_feature_local_fragment _EMISSION
			#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
			#pragma multi_compile _ _SHADOW_RECEIVER_NORMAL_BIAS
			#pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX
			#pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
			#pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
			#pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
			#pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
			#pragma multi_compile _ _EXPOSURE
			#pragma multi_compile_instancing
			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
			#include "EmberHeatMask.hlsl"

			URP_LIGHT_ACCUM4 FrostablePBR(InputData input, SurfaceData surface, bool isSpecularSetup,
				bool useSpecularHighlights, bool useAlphaPremultiply, bool useClearCoat, bool receiveShadows,
				bool isSurfaceTypeTransparent, bool useEnvironmentReflections)
			{
				float thaw = SampleEmberThaw(input.positionWS.xz);
				float upward = smoothstep(0.20, 0.85, input.normalWS.y);
				float grain = frac(dot(floor(input.positionWS * 18.0), float3(0.75488, 0.56984, 0.43829)));
				float topThaw = thaw - 0.14 * upward * (1.0 - thaw);
				float melt = smoothstep(0.08, 0.92, topThaw);
				float snow = smoothstep(0.13, 0.68, upward + 0.17 * grain) * (1.0 - melt);
				float wet = 4.0 * melt * (1.0 - melt);
				half luminance = Luminance(surface.albedo);
				half3 frozen = lerp(half3(0.12, 0.13, 0.14), half3(0.48, 0.51, 0.55), sqrt(saturate(luminance)));
				half3 frost = lerp(frozen, half3(0.57, 0.61, 0.66), snow * 0.88);
				surface.albedo = lerp(frost, surface.albedo, melt) * (1.0 - 0.16 * wet);
				surface.smoothness = lerp(surface.smoothness, 0.55, wet);
				return UniversalFragmentPBR(input, surface, isSpecularSetup, useSpecularHighlights, useAlphaPremultiply,
					useClearCoat, receiveShadows, isSurfaceTypeTransparent, useEnvironmentReflections);
			}

			// Use URP's Lit vertex, fog and GI path. Only the surface supplied to lighting changes.
			#define UniversalFragmentPBR FrostablePBR
			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
			#undef UniversalFragmentPBR
			ENDHLSL
		}

		UsePass "Universal Render Pipeline/Lit/ShadowCaster"
		UsePass "Universal Render Pipeline/Lit/DepthOnly"
		UsePass "Universal Render Pipeline/Lit/DepthNormals"
	}
}
