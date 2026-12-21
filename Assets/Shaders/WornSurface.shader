// The material of the tunnel and of everything in it: the light of the map simulation (look.js), so a room has the same depth here.
// Three things make the depth. The corners and the feet of things are dark (shade). The bumps of the texture are seen even
// far from a lamp (relief). And a side that is turned away from a lamp still gets a little of its light (wrap), because light bounces in a room.
Shader "Tunnel/Worn Surface"
{
    Properties
    {
        [MainTexture] _BaseMap ("Texture", 2D) = "white" {}
        [MainColor] _BaseColor ("Color", Color) = (1, 1, 1, 1)
        [Normal] _BumpMap ("Bumps", 2D) = "bump" {}
        _Smoothness ("Smoothness", Range(0, 1)) = 0.1
        [Toggle] _DarkAtTheFloor ("Dark at the Floor", Float) = 0
        _Opacity ("Opacity", Range(0, 1)) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _FromIt ("Its Part (One, or Src Alpha to See Through)", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _FromBehind ("The Part Behind It", Float) = 0
        [Toggle] _HidesBehind ("Hides What Is Behind", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        TEXTURE2D(_BumpMap);
        SAMPLER(sampler_BumpMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            float4 _BaseColor;
            float _Smoothness;
            float _DarkAtTheFloor;
            float _Opacity;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend [_FromIt] [_FromBehind]
            ZWrite [_HidesBehind]

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma shader_feature_local_fragment _NORMALMAP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _LIGHT_LAYERS
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            // How much light a side gets that is turned away from the lamp, out of 1.
            static const float WRAP = 0.26;
            // How fast a lamp's light gets weaker with the square of the distance, in meters.
            static const float WEAKENS = 0.35;
            // The relief: how bright a hollow is, how much a bump adds, and the side the bumps are seen from.
            static const float HOLLOW = 0.35;
            static const float BUMP = 1.05;
            static const float3 RELIEF_FROM = float3(0.42, 0.42, 0.8);
            // At the floor a thing is this bright, and from this height, in meters, it is in full light.
            static const float FOOT = 0.55;
            static const float FOOT_HEIGHT = 0.35;
            // The part of the light that is everywhere which the corners and the bumps don't darken.
            static const float FLAT_AMBIENT = 0.38;
            // The shine of the smoothest and the roughest material (the power of the highlight), and its strength.
            static const float ROUGH_POWER = 8.0;
            static const float SMOOTH_POWER = 120.0;
            static const float SHINE = 0.5;

            struct Corner
            {
                float4 place : POSITION;
                float3 normal : NORMAL;
                float4 tangent : TANGENT;
                float2 uv : TEXCOORD0;
                // The builder writes here, for the corners of the tunnel: the shade, and how much three lamps are seen from this corner.
                // White on things.
                float4 color : COLOR;
                float3 lamps : TEXCOORD1; // The groups of those three lamps.
            };

            struct Pixel
            {
                float4 place : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 world : TEXCOORD1;
                float3 normal : TEXCOORD2;
                float4 tangent : TEXCOORD3;
                float2 shadeAndFog : TEXCOORD4;
                float3 seen : TEXCOORD5;
                nointerpolation float3 lamps : TEXCOORD6;
            };

            Pixel Vertex(Corner corner)
            {
                Pixel pixel;
                pixel.world = TransformObjectToWorld(corner.place.xyz);
                pixel.place = TransformWorldToHClip(pixel.world);
                pixel.uv = TRANSFORM_TEX(corner.uv, _BaseMap);
                pixel.normal = TransformObjectToWorldNormal(corner.normal);
                pixel.tangent = float4(TransformObjectToWorldDir(corner.tangent.xyz), corner.tangent.w * GetOddNegativeScale());
                pixel.shadeAndFog = float2(corner.color.r, ComputeFogFactor(pixel.place.z));
                pixel.seen = corner.color.gba;
                pixel.lamps = corner.lamps;
                return pixel;
            }

            // The shadow of a pillar: how much of this lamp gets here. Lamps that are not one of the three are seen in full.
            float SeenFrom(Pixel pixel, uint lampGroup)
            {
                float seen = 1.0;
                for (int i = 0; i < 3; i++)
                {
                    seen = lampGroup & (1u << (uint)(pixel.lamps[i] + 0.5)) ? min(seen, pixel.seen[i]) : seen;
                }
                return seen;
            }

            float4 Fragment(Pixel pixel) : SV_Target
            {
                float3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, pixel.uv).rgb * _BaseColor.rgb;
                float3 face = normalize(pixel.normal);
                float3 bumpy = face;
                float relief = 1.0;
                #if defined(_NORMALMAP)
                    float3 bump = UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, pixel.uv));
                    relief = HOLLOW + BUMP * saturate(dot(bump, RELIEF_FROM));
                    float3 side = cross(face, pixel.tangent.xyz) * pixel.tangent.w;
                    bumpy = normalize(bump.x * pixel.tangent.xyz + bump.y * side + bump.z * face);
                #endif
                float foot = lerp(1.0, FOOT + (1.0 - FOOT) * saturate(pixel.world.y / FOOT_HEIGHT), _DarkAtTheFloor);
                float shade = pixel.shadeAndFog.x * foot;

                float3 light = SampleSH(face) * lerp(relief * shade, 1.0, FLAT_AMBIENT);
                float3 shine = 0.0;
                float3 toEye = normalize(GetWorldSpaceViewDir(pixel.world));
                #if defined(_ADDITIONAL_LIGHTS)
                    uint layers = GetMeshRenderingLayer();
                    int count = GetAdditionalLightsCount();
                    for (int i = 0; i < count; i++)
                    {
                        Light lamp = GetAdditionalLight(i, pixel.world, half4(1, 1, 1, 1));
                        #if defined(_LIGHT_LAYERS)
                            if (!IsMatchingLightLayer(lamp.layerMask, layers))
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
                        float amount;
                        if (weakens.z == 0.0)
                        {
                            // A lamp that shines all around lights the room: soft near it, and with a wrap.
                            float3 way = place.xyz - pixel.world;
                            float far = dot(way, way);
                            float inRange = saturate(1.0 - far * weakens.x);
                            float turned = saturate(dot(face, lamp.direction)) * (1.0 - WRAP) + WRAP;
                            amount = inRange * inRange / (1.0 + far * WEAKENS) * turned * relief * shade * lamp.shadowAttenuation * SeenFrom(pixel, lamp.layerMask & ~1u);
                        }
                        else
                        {
                            // A flashlight or a camera: hard light, on the bumps themselves.
                            amount = saturate(dot(bumpy, lamp.direction)) * lamp.distanceAttenuation * lamp.shadowAttenuation;
                            float glance = saturate(dot(bumpy, normalize(lamp.direction + toEye)));
                            shine += lamp.color * amount * pow(glance, lerp(ROUGH_POWER, SMOOTH_POWER, _Smoothness)) * _Smoothness * SHINE;
                        }
                        light += lamp.color * amount;
                    }
                #endif
                return float4(MixFog(albedo * light + shine, pixel.shadeAndFog.y), _Opacity);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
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
