// The material of the tunnel and of everything in it: the light of the map simulation (look.js), so a room has the same depth here.
// Three things make the depth. The corners and the feet of things are dark (shade). The bumps of the texture are seen even
// far from a lamp (relief). And a side that is turned away from a lamp still gets a little of its light (wrap), because light bounces in a room.
// In a level the light of the rooms' lamps is already in the corners of the shapes (RoomLightBaker), and only the flashlights and a few
// small lights are computed here. In the tutorial there are few lamps, and all of them are computed here.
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
        _LampPart ("Part of a Room's Lamp, the Same From Every Side (0: Lit Like a Wall)", Range(0, 1)) = 0
        _RoomLight ("The Light of the Lamps on All of It, for Whoever Walks", Vector) = (0, 0, 0, 0)
        _WeakRoomLight ("The Same, From the Weak Lamps", Vector) = (0, 0, 0, 0)
        _AmbientPart ("Part of the Light That Is Everywhere", Range(0, 1)) = 1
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
            float _LampPart;
            float4 _RoomLight;
            float4 _WeakRoomLight;
            float _AmbientPart;
        CBUFFER_END
        // How much light the lamps of the rooms give now, and the weak ones (RoomPower).
        float _RoomPower;
        float _WeakRoomPower;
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
            // How the light of a flashlight of the simulation gets weaker along its way: the power of the part that is left.
            static const float TORCH_FADE = 1.1;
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
                float4 color : COLOR; // The shade of the corner. White on things.
                // The light of the rooms' lamps that gets here, and of the weak ones. RoomLightBaker gives it to every shape in a level.
                float3 roomLight : TEXCOORD2;
                float3 weakRoomLight : TEXCOORD3;
            };

            struct Pixel
            {
                float4 place : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 world : TEXCOORD1;
                float3 normal : TEXCOORD2;
                float4 tangent : TEXCOORD3;
                float2 shadeAndFog : TEXCOORD4;
                float3 roomLight : TEXCOORD5;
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
                pixel.roomLight = corner.roomLight * _RoomPower + corner.weakRoomLight * _WeakRoomPower;
                return pixel;
            }

            // A flashlight of the simulation (GuardFlashlightBuilder): a soft edge, and it gets weaker slowly along its way.
            float TorchAmount(float3 spotDirection, float3 toLight, float4 weakens, float far)
            {
                float inCone = saturate(dot(spotDirection, toLight) * weakens.z + weakens.w);
                float left = saturate(1.0 - far * sqrt(weakens.x));
                return inCone * inCone * (3.0 - 2.0 * inCone) * pow(left, TORCH_FADE);
            }

            float4 Fragment(Pixel pixel) : SV_Target
            {
                float4 picture = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, pixel.uv);
                float3 albedo = picture.rgb * _BaseColor.rgb;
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

                float3 light = SampleSH(face) * lerp(relief * shade, 1.0, FLAT_AMBIENT) * _AmbientPart;
                light += pixel.roomLight * relief * shade;
                light += (_RoomLight.rgb * _RoomPower + _WeakRoomLight.rgb * _WeakRoomPower) * _LampPart;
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
                            float3 spotDirection = _AdditionalLightsBuffer[index].spotDirection.xyz;
                        #else
                            float4 place = _AdditionalLightsPosition[index];
                            float4 weakens = _AdditionalLightsAttenuation[index];
                            float3 spotDirection = _AdditionalLightsSpotDir[index].xyz;
                        #endif
                        // The first group is every light. A light with another group is a flashlight of the simulation.
                        uint ownGroups = lamp.layerMask & ~1u;
                        // In a scene without groups (the tutorial) every lamp that shines all around is a lamp of a room.
                        bool isFlat = _LampPart > 0.0 && weakens.z == 0.0 && layers == 1u;
                        float3 way = place.xyz - pixel.world;
                        float far = dot(way, way);
                        float amount;
                        if (weakens.z == 0.0)
                        {
                            // A lamp that shines all around lights the room: soft near it, and with a wrap.
                            float inRange = saturate(1.0 - far * weakens.x);
                            amount = inRange * inRange / (1.0 + far * WEAKENS);
                            if (isFlat)
                            {
                                amount *= _LampPart;
                            }
                            else
                            {
                                float turned = saturate(dot(face, lamp.direction)) * (1.0 - WRAP) + WRAP;
                                amount *= turned * relief * shade * lamp.shadowAttenuation;
                            }
                        }
                        else
                        {
                            // A flashlight or a camera: hard light, on the bumps themselves.
                            float reaches = ownGroups != 0u ? TorchAmount(spotDirection, lamp.direction, weakens, sqrt(far)) : lamp.distanceAttenuation;
                            amount = saturate(dot(bumpy, lamp.direction)) * reaches * lamp.shadowAttenuation;
                            float glance = saturate(dot(bumpy, normalize(lamp.direction + toEye)));
                            shine += lamp.color * amount * pow(glance, lerp(ROUGH_POWER, SMOOTH_POWER, _Smoothness)) * _Smoothness * SHINE;
                        }
                        light += lamp.color * amount;
                    }
                #endif
                return float4(MixFog(albedo * light + shine, pixel.shadeAndFog.y), _Opacity * picture.a);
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
