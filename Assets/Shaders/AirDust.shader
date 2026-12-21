// The dust in the air: small soft dots that always turn to the camera. It is one still mesh, so 1400 dots are one draw.
// Every dot is four corners at the same place. The first texture coordinate says which corner it is, from -1 to 1.
Shader "Tunnel/Air Dust"
{
    Properties
    {
        [MainColor] _BaseColor ("Color. Its alpha is how much of the middle of a dot is seen", Color) = (1, 1, 1, 0.3)
        _Size ("The width of a dot, in meters", Float) = 0.02
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _Size;
            CBUFFER_END

            struct Attributes
            {
                float4 place : POSITION;
                float2 corner : TEXCOORD0;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 corner : TEXCOORD0;
                float fog : TEXCOORD1;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                float3 seen = TransformWorldToView(TransformObjectToWorld(input.place.xyz));
                seen.xy += input.corner * _Size * 0.5;
                output.position = TransformWViewToHClip(seen);
                output.corner = input.corner;
                output.fog = ComputeFogFactor(output.position.z);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                // Full in the middle, and nothing at the edge.
                half soft = saturate(1.0 - length(input.corner));
                return half4(MixFog(_BaseColor.rgb, input.fog), _BaseColor.a * soft);
            }
            ENDHLSL
        }
    }
}
