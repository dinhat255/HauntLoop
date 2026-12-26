// How a world sprite looks at night. Used by LitSprite.shader and by the Custom Function node of Dissolve.shadergraph.
#ifndef NIGHT_LIGHT_INCLUDED
#define NIGHT_LIGHT_INCLUDED

#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

// Written by LightMap.cs. The rect is zero while no light map is running, for example in the menu.
TEXTURE2D(_LightMapTex);
SAMPLER(sampler_point_clamp);
float4 _LightMapRect;

// Two alpha codes mark light sources inside a sprite. Glow pixels stay bright everywhere.
// Ember pixels are dark holes that light up away from the lantern, like the face of a jack-o'-lantern.
bool IsGlow(half alpha) { return alpha > .97 && alpha < .99; }
bool IsEmber(half alpha) { return alpha > .95 && alpha <= .97; }

// rgb and the result are sRGB colours.
half3 ApplyNight(half3 rgb, half alpha, float2 world, half3 nightColor, half nightBrightness, half nightColorAmount, half lightBrightness)
{
    half value = dot(rgb, half3(.3, .59, .11));
    float2 mapUV = (world - _LightMapRect.xy) * _LightMapRect.zw;
    half4 light = _LightMapRect.z > 0 ? SAMPLE_TEXTURE2D(_LightMapTex, sampler_point_clamp, mapUV) : half4(1, 1, 1, 1);
    half3 dark = lerp(rgb, value * nightColor * 1.7, nightColorAmount) * nightBrightness;
    half3 lit = min(1, rgb * light.rgb * lightBrightness);
    if (IsGlow(alpha)) return rgb;
    return IsEmber(alpha) ? lerp(rgb, half3(.07, .03, .08), light.a) : lerp(dark, lit, light.a);
}

// For Shader Graph, which works with linear colours.
void NightLight_float(float4 Texel, float3 WorldPosition, float3 NightColor, float NightBrightness, float NightColorAmount,
    out float3 Color, out float Alpha)
{
    half3 rgb = ApplyNight(LinearToSRGB(Texel.rgb), Texel.a, WorldPosition.xy, NightColor, NightBrightness, NightColorAmount, 1);
    Color = SRGBToLinear(rgb);
    Alpha = IsGlow(Texel.a) || IsEmber(Texel.a) ? 1 : Texel.a;
}

void NightLight_half(half4 Texel, float3 WorldPosition, half3 NightColor, half NightBrightness, half NightColorAmount,
    out half3 Color, out half Alpha)
{
    half3 rgb = ApplyNight(LinearToSRGB(Texel.rgb), Texel.a, WorldPosition.xy, NightColor, NightBrightness, NightColorAmount, 1);
    Color = SRGBToLinear(rgb);
    Alpha = IsGlow(Texel.a) || IsEmber(Texel.a) ? 1 : Texel.a;
}

#endif
