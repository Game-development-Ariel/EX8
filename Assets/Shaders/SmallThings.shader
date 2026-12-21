// The hero's hands, what he holds, and the small things he takes and moves: the light of the map simulation (three.js, Phong).
// The lamps of the rooms don't reach them, because they can be anywhere. They have a weak light of their own instead, so they are
// always seen a little in the dark, and the light around him, his lamp and the flashlights of the guards light them.
Shader "Tunnel/Small Things"
{
    Properties
    {
        [MainTexture] _BaseMap ("Texture", 2D) = "white" {}
        [MainColor] _BaseColor ("Color", Color) = (1, 1, 1, 1)
        _Glow ("Its Own Light", Float) = 0.2
        _Shine ("How Narrow the Shine Is", Float) = 8
        [Toggle] _LookOfCorners ("Every Corner Has Its Own Light and Shine (in the Texture Place)", Float) = 0
        _ShineColor ("Color of the Shine", Color) = (0.28, 0.28, 0.28, 1)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        // The blade, the sleeve and the blanket are thin sheets, seen from both sides.
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            float4 _BaseColor;
            float4 _ShineColor;
            float _Glow;
            float _Shine;
            float _LookOfCorners;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _LIGHT_LAYERS
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            // The model keeps the shine of a corner divided by this.
            static const float MOST_SHINE = 100.0;
            // How the shine of a surface grows when the light only touches it (the formula of the simulation, Schlick's).
            static const float2 TOUCHES = float2(-5.55473, -6.98316);
            static const float SHINE_SPREAD = 0.25;

            struct Corner
            {
                float4 place : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Pixel
            {
                float4 place : SV_POSITION;
                float3 uvAndFog : TEXCOORD0;
                float3 world : TEXCOORD1;
                float3 normal : TEXCOORD2;
                float4 color : COLOR;
            };

            Pixel Vertex(Corner corner)
            {
                Pixel pixel;
                pixel.world = TransformObjectToWorld(corner.place.xyz);
                pixel.place = TransformWorldToHClip(pixel.world);
                pixel.uvAndFog = float3(corner.uv, ComputeFogFactor(pixel.place.z));
                pixel.normal = TransformObjectToWorldNormal(corner.normal);
                pixel.color = corner.color;
                return pixel;
            }

            float3 Shine(float3 face, float3 toLamp, float3 toEye, float power)
            {
                float3 between = normalize(toLamp + toEye);
                float side = saturate(dot(toLamp, between));
                float touching = exp2((TOUCHES.x * side + TOUCHES.y) * side);
                float3 mirrored = _ShineColor.rgb + (1.0 - _ShineColor.rgb) * touching;
                return mirrored * SHINE_SPREAD * (power * 0.5 + 1.0) * pow(saturate(dot(face, between)), power);
            }

            float4 Fragment(Pixel pixel, bool isFront : SV_IsFrontFace) : SV_Target
            {
                float3 picture = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, TRANSFORM_TEX(pixel.uvAndFog.xy, _BaseMap)).rgb * pixel.color.rgb;
                float3 color = picture * _BaseColor.rgb;
                float3 light = picture * lerp(_Glow, pixel.uvAndFog.x, _LookOfCorners);
                float shine = lerp(_Shine, pixel.uvAndFog.y * MOST_SHINE, _LookOfCorners);
                float3 face = normalize(pixel.normal) * (isFront ? 1.0 : -1.0);
                float3 toEye = normalize(GetWorldSpaceViewDir(pixel.world));
                #if defined(_ADDITIONAL_LIGHTS)
                    int count = GetAdditionalLightsCount();
                    for (int i = 0; i < count; i++)
                    {
                        Light lamp = GetAdditionalLight(i, pixel.world);
                        #if defined(_LIGHT_LAYERS)
                            // Every lamp of a room has a group of its own. The other lights are in the first group.
                            if (lamp.layerMask & ~1u)
                            {
                                continue;
                            }
                        #endif
                        int index = GetPerObjectLightIndex(i);
                        #if USE_STRUCTURED_BUFFER_FOR_LIGHT_DATA
                            float4 place = _AdditionalLightsBuffer[index].position;
                            float4 weakens = _AdditionalLightsBuffer[index].attenuation;
                        #else
                            float4 place = _AdditionalLightsPosition[index];
                            float4 weakens = _AdditionalLightsAttenuation[index];
                        #endif
                        float amount = lamp.distanceAttenuation;
                        if (weakens.z == 0.0)
                        {
                            // A light that shines all around. weakens.x is 1 divided by the square of its range.
                            float left = saturate(1.0 - length(place.xyz - pixel.world) * sqrt(weakens.x));
                            amount = left * left;
                        }
                        amount *= saturate(dot(face, lamp.direction));
                        light += lamp.color * amount * (color + Shine(face, lamp.direction, toEye, shine));
                    }
                #endif
                return float4(MixFog(light, pixel.uvAndFog.z), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment

            float4 Vertex(float4 place : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(place.xyz);
            }

            float Fragment() : SV_Target
            {
                return 0.0;
            }
            ENDHLSL
        }
    }
}
