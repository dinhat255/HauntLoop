// World sprites after dark. Light comes from the light map that LightMap renders on the pixel grid.
// Two alpha codes mark light sources inside a sprite. Glow pixels stay bright everywhere.
// Ember pixels are dark holes that light up away from the lantern, like the face of a jack-o'-lantern.
Shader "HauntLoop/Lit Sprite"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _NightColor ("Night tint", Color) = (.42, .4, .72, 1)
        _NightBrightness ("Brightness in the dark", Range(0, 1)) = .4
        _NightColorAmount ("Night tint amount", Range(0, 1)) = .6
        _LightBrightness ("Brightness in the light", Range(.5, 2)) = 1
        [Toggle] _Frozen ("Ice palette", Float) = 0
        [Toggle] _Flash ("Hit silhouette", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma multi_compile_instancing

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 mapUV : TEXCOORD1;
                half4 color : COLOR;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            // Written by LightMap.cs. The rect is zero while no light map is running, for example in the menu.
            TEXTURE2D(_LightMapTex);
            SAMPLER(sampler_point_clamp);
            float4 _LightMapRect;

            CBUFFER_START(UnityPerMaterial)
                half4 _Color, _NightColor;
                half _NightBrightness, _NightColorAmount, _LightBrightness, _Frozen, _Flash;
            CBUFFER_END

            Varyings Vertex(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                SetUpSpriteInstanceProperties();
                float3 position = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                float3 world = TransformObjectToWorld(position);
                Varyings output;
                output.positionCS = TransformWorldToHClip(world);
                output.uv = input.uv;
                output.mapUV = (world.xy - _LightMapRect.xy) * _LightMapRect.zw;
                output.color = input.color * _Color * unity_SpriteColor;
                return output;
            }

            // Every brightness step maps to one flat ice colour. Outlines and shadows keep their own.
            half3 Freeze(half3 rgb, half value)
            {
                return value < .17 ? rgb : value < .34 ? half3(.18, .28, .55) : value < .55 ? half3(.31, .55, .82) :
                    value < .8 ? half3(.56, .84, .96) : half3(.92, .98, 1);
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half4 texel = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                bool glows = texel.a > .97 && texel.a < .99, ember = texel.a > .95 && texel.a <= .97;
                half alpha = glows || ember ? 1 : texel.a;
                half3 rgb = LinearToSRGB(texel.rgb);
                half value = dot(rgb, half3(.3, .59, .11));
                if (_Flash > 0)
                {
                    rgb = value < .17 || ember ? half3(.86, .62, .5) : half3(1, .96, .87);
                    return half4(SRGBToLinear(rgb), alpha * step(.6, alpha) * input.color.a);
                }
                if (_Frozen > 0) rgb = Freeze(rgb, value);
                half4 light = _LightMapRect.z > 0 ? SAMPLE_TEXTURE2D(_LightMapTex, sampler_point_clamp, input.mapUV) : half4(1, 1, 1, 1);
                half3 dark = lerp(rgb, value * _NightColor.rgb * 1.7, _NightColorAmount) * _NightBrightness;
                half3 lit = min(1, rgb * light.rgb * _LightBrightness);
                rgb = glows ? rgb : ember ? lerp(rgb, half3(.07, .03, .08), light.a) : lerp(dark, lit, light.a);
                return half4(SRGBToLinear(rgb) * input.color.rgb, alpha * input.color.a);
            }
            ENDHLSL
        }
    }
}
