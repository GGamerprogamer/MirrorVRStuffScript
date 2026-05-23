Shader "Custom/HDRP/SubnauticaWaterFixed"
{
    Properties
    {
        [Header(Water Colors)]
        _DeepColor("Deep Water Color", Color) = (0.0, 0.18, 0.28, 1)
        _ShallowColor("Shallow Water Color", Color) = (0.12, 0.65, 0.72, 1)
        _WaterFogColor("Water Fog Color", Color) = (0.02, 0.25, 0.35, 1)
        _HorizonColor("Horizon Color", Color) = (0.22, 0.55, 0.68, 1)

        [Header(Normal Maps)]
        _WaveNormalA("Wave Normal A", 2D) = "bump" {}
        _WaveNormalB("Wave Normal B", 2D) = "bump" {}
        _WaveTiling("Wave Tiling", Float) = 1
        _WaveStrength("Wave Normal Strength", Range(0, 2)) = 0.5
        _WaveSpeedA("Wave Speed A", Vector) = (0.05, 0.02, 0, 0)
        _WaveSpeedB("Wave Speed B", Vector) = (-0.03, 0.04, 0, 0)

        [Header(Refraction)]
        _RefractionStrength("Refraction Strength", Range(0, 0.5)) = 0.04
        _Transparency("Max Transparency", Range(0, 1)) = 0.85

        [Header(Fresnel and Specular)]
        _FresnelPower("Fresnel Power", Range(1, 10)) = 5
        _FresnelIntensity("Fresnel Intensity", Range(0, 3)) = 1.0
        _SpecularPower("Specular Power", Range(1, 512)) = 128
        _SpecularIntensity("Specular Intensity", Range(0, 5)) = 2.0

        [Header(Underwater Fog)]
        _WaterFogDensity("Water Fog Density", Range(0, 1)) = 0.08
        _DepthColorGradient("Depth Color Gradient", Range(0.01, 2)) = 0.3

        [Header(Caustics)]
        _CausticsTex("Caustics Texture", 2D) = "white" {}
        _CausticsScale("Caustics Scale", Float) = 0.15
        _CausticsIntensity("Caustics Intensity", Range(0, 5)) = 1.5
        _CausticsSpeed("Caustics Speed", Float) = 0.2
        _CausticsDepthFade("Caustics Depth Fade", Range(0, 20)) = 8

        [Header(Foam)]
        _FoamTex("Foam Texture", 2D) = "white" {}
        _FoamIntensity("Foam Intensity", Range(0, 3)) = 1.2
        _FoamThreshold("Foam Edge Width", Range(0.01, 5)) = 0.8
        _FoamSpeed("Foam Scroll Speed", Float) = 0.1

        [Header(Vertex Waves)]
        _WaveAmplitude("Wave Amplitude", Float) = 0.3
        _WaveFrequency("Wave Frequency", Float) = 1.2
        _WaveSpeed("Wave Speed", Float) = 1.0
        _WaveSteepness("Wave Steepness", Range(0, 1)) = 0.4

        [Header(Subsurface Scattering)]
        _SSSColor("SSS Color", Color) = (0.1, 0.4, 0.3, 1)
        _SSSIntensity("SSS Intensity", Range(0, 3)) = 0.8
        _SSSDistortion("SSS Distortion", Range(0, 1)) = 0.3
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "HDRenderPipeline"
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
        }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
        #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"

        // ---------------------------------------------------------
        // Textures
        // ---------------------------------------------------------

        TEXTURE2D(_WaveNormalA);
        SAMPLER(sampler_WaveNormalA);

        TEXTURE2D(_WaveNormalB);
        SAMPLER(sampler_WaveNormalB);

        TEXTURE2D(_CausticsTex);
        SAMPLER(sampler_CausticsTex);

        TEXTURE2D(_FoamTex);
        SAMPLER(sampler_FoamTex);

        // ---------------------------------------------------------
        // Properties
        // ---------------------------------------------------------

        float4 _DeepColor;
        float4 _ShallowColor;
        float4 _WaterFogColor;
        float4 _HorizonColor;

        float _WaveTiling;
        float _WaveStrength;
        float4 _WaveSpeedA;
        float4 _WaveSpeedB;

        float _RefractionStrength;
        float _Transparency;

        float _FresnelPower;
        float _FresnelIntensity;
        float _SpecularPower;
        float _SpecularIntensity;

        float _WaterFogDensity;
        float _DepthColorGradient;

        float _CausticsScale;
        float _CausticsIntensity;
        float _CausticsSpeed;
        float _CausticsDepthFade;

        float _FoamIntensity;
        float _FoamThreshold;
        float _FoamSpeed;

        float _WaveAmplitude;
        float _WaveFrequency;
        float _WaveSpeed;
        float _WaveSteepness;

        float4 _SSSColor;
        float _SSSIntensity;
        float _SSSDistortion;

        // ---------------------------------------------------------
        // Structs
        // ---------------------------------------------------------

        struct Attributes
        {
            float3 positionOS : POSITION;
            float3 normalOS   : NORMAL;
            float4 tangentOS  : TANGENT;
            float2 uv         : TEXCOORD0;
        };

        struct Varyings
        {
            float4 positionCS  : SV_POSITION;
            float3 positionWS  : TEXCOORD0;
            float3 normalWS    : TEXCOORD1;
            float2 uv          : TEXCOORD2;
            float3 viewDirWS   : TEXCOORD3;
            float3 tangentWS   : TEXCOORD4;
            float3 bitangentWS : TEXCOORD5;
            float4 screenPos   : TEXCOORD6;
        };

        // ---------------------------------------------------------
        // Gerstner Wave (proper implementation with XZ displacement)
        // ---------------------------------------------------------

        struct GerstnerResult
        {
            float3 position;
            float3 normal;
            float3 tangent;
        };

        GerstnerResult ComputeGerstnerWave(float3 posWS, float2 dir, float amplitude,
                                            float frequency, float speed, float steepness)
        {
            GerstnerResult result;

            float2 d = normalize(dir);
            float f = frequency;
            float a = amplitude;
            float s = steepness;
            float phi = speed * f;

            float dotD = dot(d, posWS.xz);
            float wave = dotD * f + _Time.y * phi;
            float sinW = sin(wave);
            float cosW = cos(wave);

            float qa = s * a;

            result.position.x = posWS.x + qa * d.x * cosW;
            result.position.z = posWS.z + qa * d.y * cosW;
            result.position.y = posWS.y + a * sinW;

            float wa = f * a;

            result.normal.x = -d.x * wa * cosW;
            result.normal.z = -d.y * wa * cosW;
            result.normal.y = 1.0 - s * wa * sinW;
            result.normal = normalize(result.normal);

            result.tangent.x = 1.0 - s * d.x * d.x * wa * sinW;
            result.tangent.z = -s * d.x * d.y * wa * sinW;
            result.tangent.y = d.x * wa * cosW;
            result.tangent = normalize(result.tangent);

            return result;
        }

        GerstnerResult CombinedWaves(float3 posWS)
        {
            GerstnerResult wave1 = ComputeGerstnerWave(
                posWS, float2(1.0, 0.6), _WaveAmplitude, _WaveFrequency,
                _WaveSpeed, _WaveSteepness);

            GerstnerResult wave2 = ComputeGerstnerWave(
                posWS, float2(-0.4, 1.0), _WaveAmplitude * 0.6,
                _WaveFrequency * 1.4, _WaveSpeed * 1.1, _WaveSteepness * 0.8);

            GerstnerResult wave3 = ComputeGerstnerWave(
                posWS, float2(0.7, -0.5), _WaveAmplitude * 0.35,
                _WaveFrequency * 2.1, _WaveSpeed * 0.9, _WaveSteepness * 0.6);

            GerstnerResult combined;
            combined.position = wave1.position
                + (wave2.position - posWS)
                + (wave3.position - posWS);

            combined.normal = normalize(
                wave1.normal + wave2.normal + wave3.normal);

            combined.tangent = normalize(
                wave1.tangent + wave2.tangent + wave3.tangent);

            return combined;
        }

        // ---------------------------------------------------------
        // Normal map blending (Reoriented Normal Mapping)
        // ---------------------------------------------------------

        float3 BlendNormalsRNM(float3 n1, float3 n2)
        {
            float3 t = n1 + float3(0, 0, 1);
            float3 u = n2 * float3(-1, -1, 1);
            return normalize(t * dot(t, u) - u * t.z);
        }

        // ---------------------------------------------------------
        // Dual-layer animated normals
        // ---------------------------------------------------------

        float3 GetWaveNormal(float2 uv, float3 normalWS, float3 tangentWS,
                             float3 bitangentWS)
        {
            float2 uvA = uv * _WaveTiling + _Time.y * _WaveSpeedA.xy;
            float2 uvB = uv * _WaveTiling * 1.3 + _Time.y * _WaveSpeedB.xy;

            float3 n1 = UnpackNormal(
                SAMPLE_TEXTURE2D(_WaveNormalA, sampler_WaveNormalA, uvA));
            float3 n2 = UnpackNormal(
                SAMPLE_TEXTURE2D(_WaveNormalB, sampler_WaveNormalB, uvB));

            float3 blended = BlendNormalsRNM(n1, n2);
            blended.xy *= _WaveStrength;
            blended = normalize(blended);

            float3x3 TBN = float3x3(tangentWS, bitangentWS, normalWS);
            return normalize(mul(blended, TBN));
        }

        // ---------------------------------------------------------
        // Depth helpers
        // ---------------------------------------------------------

        float SampleSceneDepth(float2 screenUV)
        {
            uint2 pixelPos = uint2(screenUV * _ScreenSize.xy);
            float rawDepth = LOAD_TEXTURE2D_X(_CameraDepthTexture, pixelPos).r;
            return LinearEyeDepth(rawDepth, _ZBufferParams);
        }

        // ---------------------------------------------------------
        // Refraction
        // ---------------------------------------------------------

        float3 GetRefractionColor(float2 screenUV, float3 waveNormal,
                                   float depthDiff)
        {
            float refrScale = saturate(depthDiff * 0.5) * _RefractionStrength;
            float2 distortion = waveNormal.xy * refrScale;
            float2 refractedUV = saturate(screenUV + distortion);

            float3 sceneColor = SAMPLE_TEXTURE2D_X_LOD(
                _ColorPyramidTexture, s_linear_clamp_sampler, refractedUV, 0).rgb;

            return sceneColor;
        }

        // ---------------------------------------------------------
        // Caustics (dual-layer with depth fade)
        // ---------------------------------------------------------

        float3 GetCaustics(float3 positionWS, float depthDiff)
        {
            float depthFade = 1.0 - saturate(depthDiff / _CausticsDepthFade);
            if (depthFade < 0.01) return 0;

            float t = _Time.y * _CausticsSpeed;
            float2 uv1 = positionWS.xz * _CausticsScale + t * float2(0.3, 0.2);
            float2 uv2 = positionWS.xz * _CausticsScale * 1.4 - t * float2(0.2, 0.35);

            float c1 = SAMPLE_TEXTURE2D(_CausticsTex, sampler_CausticsTex, uv1).r;
            float c2 = SAMPLE_TEXTURE2D(_CausticsTex, sampler_CausticsTex, uv2).r;

            float caustics = min(c1, c2);

            return caustics * _CausticsIntensity * depthFade;
        }

        // ---------------------------------------------------------
        // Foam (edge-based with depth difference)
        // ---------------------------------------------------------

        float GetFoam(float2 uv, float depthDiff)
        {
            float edgeMask = 1.0 - saturate(depthDiff / _FoamThreshold);
            edgeMask = edgeMask * edgeMask;

            float2 foamUV = uv * 4.0 + _Time.y * _FoamSpeed;
            float foamTex = SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, foamUV).r;

            float2 foamUV2 = uv * 6.0 - _Time.y * _FoamSpeed * 0.7;
            float foamTex2 = SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, foamUV2).r;

            float foam = edgeMask * max(foamTex, foamTex2) * _FoamIntensity;
            return saturate(foam);
        }

        // ---------------------------------------------------------
        // Underwater fog
        // ---------------------------------------------------------

        float3 ApplyUnderwaterFog(float3 color, float depthDiff)
        {
            float fog = 1.0 - exp(-depthDiff * _WaterFogDensity);
            return lerp(color, _WaterFogColor.rgb, saturate(fog));
        }

        // ---------------------------------------------------------
        // Subsurface scattering approximation
        // ---------------------------------------------------------

        float3 SubsurfaceScattering(float3 viewDir, float3 lightDir,
                                     float3 normal, float depthDiff)
        {
            float3 H = normalize(lightDir + normal * _SSSDistortion);
            float VdotH = pow(saturate(dot(viewDir, -H)), 3.0);
            float depthAtten = saturate(1.0 - depthDiff * 0.15);
            return _SSSColor.rgb * VdotH * _SSSIntensity * depthAtten;
        }

        ENDHLSL

        Pass
        {
            Name "ForwardWater"

            Blend SrcAlpha OneMinusSrcAlpha
            Cull Back
            ZWrite Off
            ZTest LEqual

            HLSLPROGRAM

            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag

            Varyings Vert(Attributes IN)
            {
                Varyings OUT;

                float3 posWS = TransformObjectToWorld(IN.positionOS);

                GerstnerResult waves = CombinedWaves(posWS);

                OUT.positionWS = waves.position;
                OUT.positionCS = TransformWorldToHClip(waves.position);
                OUT.normalWS = waves.normal;
                OUT.tangentWS = waves.tangent;
                OUT.bitangentWS = cross(waves.normal, waves.tangent);
                OUT.uv = IN.uv;
                OUT.viewDirWS = normalize(GetCameraPositionWS() - waves.position);
                OUT.screenPos = ComputeScreenPos(OUT.positionCS);

                return OUT;
            }

            float4 Frag(Varyings IN) : SV_Target
            {
                float2 screenUV = IN.positionCS.xy / _ScreenSize.xy;

                // Scene depth vs surface depth
                float sceneDepth = SampleSceneDepth(screenUV);
                float surfaceDepth = IN.positionCS.w;
                float depthDiff = max(0, sceneDepth - surfaceDepth);

                // Normal mapping
                float3 waveNormal = GetWaveNormal(
                    IN.uv, IN.normalWS, IN.tangentWS, IN.bitangentWS);

                float3 viewDir = normalize(IN.viewDirWS);

                // Depth-based water color
                float depthFactor = saturate(depthDiff * _DepthColorGradient);
                float3 waterColor = lerp(
                    _ShallowColor.rgb, _DeepColor.rgb, depthFactor);

                // Horizon blend
                float horizonFactor = 1.0 - saturate(
                    dot(float3(0, 1, 0), viewDir));
                horizonFactor = pow(horizonFactor, 3.0);
                waterColor = lerp(waterColor, _HorizonColor.rgb, horizonFactor * 0.4);

                // Fresnel
                float NdotV = saturate(dot(waveNormal, viewDir));
                float fresnel = pow(1.0 - NdotV, _FresnelPower) * _FresnelIntensity;
                fresnel = saturate(fresnel);

                // Refraction (sample scene behind the water)
                float3 refractedScene = GetRefractionColor(
                    screenUV, waveNormal, depthDiff);
                refractedScene = ApplyUnderwaterFog(refractedScene, depthDiff);

                // Blend refracted scene with water color based on depth + fresnel
                float waterOpacity = saturate(depthFactor + fresnel);
                float3 color = lerp(refractedScene, waterColor, waterOpacity);

                // Specular highlight (simple Blinn-Phong against main light)
                float3 lightDir = normalize(float3(0.3, 1.0, 0.2));
                float3 halfDir = normalize(lightDir + viewDir);
                float spec = pow(max(dot(waveNormal, halfDir), 0), _SpecularPower);
                color += spec * _SpecularIntensity;

                // Subsurface scattering
                color += SubsurfaceScattering(
                    viewDir, lightDir, waveNormal, depthDiff);

                // Caustics
                color += GetCaustics(IN.positionWS, depthDiff);

                // Foam
                float foam = GetFoam(IN.uv, depthDiff);
                color = lerp(color, float3(1, 1, 1), foam);

                // Depth-based alpha: shallow = more transparent
                float alpha = lerp(
                    _Transparency * 0.4, _Transparency,
                    saturate(depthDiff * 0.5));
                alpha = max(alpha, foam);

                return float4(color, alpha);
            }

            ENDHLSL
        }
    }

    FallBack Off
}
