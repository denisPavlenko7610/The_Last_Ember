#ifndef LAST_EMBER_HEAT_MASK_INCLUDED
#define LAST_EMBER_HEAT_MASK_INCLUDED

TEXTURE2D(_EmberHeatMask);
SAMPLER(sampler_EmberHeatMask);
float4 _EmberHeatRect;

float SampleEmberThaw(float2 worldXZ)
{
	float2 uv = (worldXZ - _EmberHeatRect.xy) * _EmberHeatRect.zw;
	float inside = all(uv >= 0.0) && all(uv <= 1.0) && all(_EmberHeatRect.zw > 0.0);
	return SAMPLE_TEXTURE2D(_EmberHeatMask, sampler_EmberHeatMask, saturate(uv)).r * inside;
}

#endif
