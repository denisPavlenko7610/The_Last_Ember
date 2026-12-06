Shader "LE/ThawSprouts"
{
	SubShader
	{
		Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
		Pass
		{
			Tags { "LightMode" = "UniversalForwardOnly" }
			Cull Off
			HLSLPROGRAM
			#pragma target 3.0
			#pragma vertex Vert
			#pragma fragment Frag
			#pragma multi_compile_fog
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			#include "EmberHeatMask.hlsl"

			struct Attributes
			{
				float4 positionOS : POSITION;
				float2 root : TEXCOORD0;
				half4 color : COLOR;
			};

			struct Varyings
			{
				float4 positionCS : SV_POSITION;
				half4 color : COLOR;
				half fog : TEXCOORD0;
			};

			Varyings Vert(Attributes input)
			{
				float3 world = TransformObjectToWorld(input.positionOS.xyz);
				float3 root = TransformObjectToWorld(float3(input.root.x, 0, input.root.y));
				float2 uv = (root.xz - _EmberHeatRect.xy) * _EmberHeatRect.zw;
				float thaw = SAMPLE_TEXTURE2D_LOD(_EmberHeatMask, sampler_EmberHeatMask, saturate(uv), 0).r;
				float growth = smoothstep(0.52, 0.96, thaw);
				world = lerp(root, world, growth);
				Varyings output;
				output.positionCS = TransformWorldToHClip(world);
				output.color = input.color;
				output.fog = ComputeFogFactor(output.positionCS.z);
				return output;
			}

			half4 Frag(Varyings input) : SV_Target
			{
				return half4(MixFog(input.color.rgb, input.fog), 1);
			}
			ENDHLSL
		}
	}
}
