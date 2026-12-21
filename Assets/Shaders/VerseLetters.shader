// Draws the letters of a verse, and the grains of light they are made of: the color of every corner of the mesh, with the shape
// taken from the see-through part of the texture. It ignores the lights, because the letters shine by themselves.
// A color above 1 glares. The depth test is chosen in the material: letters in the air are seen over everything, and letters in the stone are not.
Shader "Tunnel/Verse Letters"
{
    Properties
    {
        [MainTexture] _MainTex ("Shapes", 2D) = "white" {}
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("Depth Test", Float) = 4
        _Shine ("Shine", Float) = 1
        [MainColor] _Tint ("Tint", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            ZTest [_ZTest]
            Offset -1, -1

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float _ZTest;
                float _Shine;
                float4 _Tint;
            CBUFFER_END

            struct Corner
            {
                float4 place : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Pixel
            {
                float4 place : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                float fog : TEXCOORD1;
            };

            Pixel Vertex(Corner corner)
            {
                Pixel pixel;
                pixel.place = TransformObjectToHClip(corner.place.xyz);
                pixel.uv = corner.uv;
                pixel.color = corner.color * _Tint;
                pixel.fog = ComputeFogFactor(pixel.place.z);
                return pixel;
            }

            float4 Fragment(Pixel pixel) : SV_Target
            {
                float shape = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, pixel.uv).a;
                float3 color = MixFog(pixel.color.rgb * _Shine, pixel.fog);
                return float4(color, pixel.color.a * shape);
            }
            ENDHLSL
        }
    }
}
