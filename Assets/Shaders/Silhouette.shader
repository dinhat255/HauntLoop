// Turns an interface picture into a dark shape against a light: a glowing upper edge, low light at the sides.
// Used for every hero who does not stand in the middle of the hero page.
Shader "HauntLoop/Silhouette"
{
    Properties
    {
        _MainTex ("Sheet", 2D) = "white" {}
        _FillColor ("Shape", Color) = (.07, .031, .078, 1)
        _TopColor ("Upper edge", Color) = (.933, .455, .125, 1)
        _SideColor ("Side edge", Color) = (.361, .11, .118, 1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "PreviewType"="Plane" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 _FillColor, _TopColor, _SideColor;

            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings Vertex(appdata_img input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.uv = input.texcoord;
                return output;
            }

            bool Empty(float2 uv, float x, float y)
            {
                return tex2D(_MainTex, uv + float2(x, y) * _MainTex_TexelSize.xy).a < .5;
            }

            fixed4 Fragment(Varyings input) : SV_Target
            {
                if (Empty(input.uv, 0, 0)) discard;
                if (Empty(input.uv, 0, 1)) return _TopColor;
                return Empty(input.uv, 1, 0) || Empty(input.uv, -1, 0) ? _SideColor : _FillColor;
            }
            ENDHLSL
        }
    }
}
