// Draws all lights of a frame into a map with one texel per world pixel.
// Red, green and blue hold the mixed tint. Alpha holds the brightness of the strongest light. Both use flat steps.
Shader "HauntLoop/Light Map"
{
    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "UnityCG.cginc"
            #define CAPACITY 48
            #define STEPS 4.0
            #define TINTS 14.0

            // xy is the position, z the radius and w the power.
            float4 _LightPositions[CAPACITY];
            float4 _LightColors[CAPACITY];
            int _LightCount;
            float4 _LightArea;

            static const float Bayer[16] = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };

            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings Vertex(appdata_img input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.uv = input.texcoord;
                return output;
            }

            float4 Fragment(Varyings input) : SV_Target
            {
                float2 pixel = floor(input.uv * _LightArea.zw * 16);
                float2 world = _LightArea.xy + (pixel + .5) / 16;
                float best = 0;
                float4 mix = 0;
                for (int i = 0; i < _LightCount; i++)
                {
                    float2 gap = world - _LightPositions[i].xy;
                    // The ground is seen at an angle, so a pool of light is wider than high.
                    gap.y *= 1.18;
                    float level = saturate((1 - length(gap) / _LightPositions[i].z) * 2) * _LightPositions[i].w;
                    best = max(best, level);
                    // Squared, so the stronger light keeps its colour and only the border mixes.
                    mix += float4(_LightColors[i].rgb, 1) * level * level;
                }
                // Anchor the pattern to the world, so it never crawls while the camera moves.
                float2 cell = floor(world * 16);
                float threshold = Bayer[(int)(fmod(fmod(cell.y, 4) + 4, 4) * 4 + fmod(fmod(cell.x, 4) + 4, 4))] / 16 - .47;
                float flat = round(best * STEPS + threshold * .45) / STEPS;
                float3 tint = mix.a > 0 ? mix.rgb / mix.a : 1;
                return float4(floor(tint * TINTS + threshold + .97) / TINTS, flat);
            }
            ENDHLSL
        }
    }
}
