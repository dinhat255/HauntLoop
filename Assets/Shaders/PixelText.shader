// TextMeshPro shader for the pixel fonts. Adds a shadow one font pixel to the right and below.
Shader "HauntLoop/Pixel Text"
{
    Properties
    {
        _MainTex ("Font Atlas", 2D) = "white" {}
        _ShadowColor ("Shadow", Color) = (.07, .03, .08, 1)
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "UnityCG.cginc"

            struct Attributes
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 _ShadowColor;

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.color = input.color;
                output.uv = input.uv;
                return output;
            }

            fixed4 Fragment(Varyings input) : SV_Target
            {
                fixed letter = tex2D(_MainTex, input.uv).a;
                fixed shadow = tex2D(_MainTex, input.uv + _MainTex_TexelSize.xy * float2(-1, 1)).a * _ShadowColor.a;
                fixed3 rgb = lerp(_ShadowColor.rgb, input.color.rgb, letter);
                return fixed4(rgb, max(letter, shadow) * input.color.a);
            }
            ENDHLSL
        }
    }
}
