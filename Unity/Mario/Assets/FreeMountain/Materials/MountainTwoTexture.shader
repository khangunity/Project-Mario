
Shader "Custom/URP/MountainTwoTexture"
{
    Properties
    {
        [MainTexture] _BaseMap ("Base Map (RGB)", 2D) = "white" {}
        [MainColor] _BaseColor ("Base Color", Color) = (1,1,1,1)

        [Normal] _NormalMap ("Normal Map", 2D) = "bump" {}
        _NormalScale ("Normal Strength", Range(0,2)) = 1

        [Header(Lighting Control)]
        _LightInfluence ("Light Influence", Range(0,1)) = 0

        _AmbientStrength ("Ambient Strength", Range(0,2)) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            Cull Back
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM

            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            TEXTURE2D(_NormalMap);
            SAMPLER(sampler_NormalMap);

            CBUFFER_START(UnityPerMaterial)

                float4 _BaseMap_ST;
                float4 _NormalMap_ST;

                half4 _BaseColor;

                half _NormalScale;
                half _LightInfluence;
                half _AmbientStrength;

            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;

                float3 positionWS : TEXCOORD0;

                half3 normalWS : TEXCOORD1;
                half3 tangentWS : TEXCOORD2;
                half3 bitangentWS : TEXCOORD3;

                float2 uvBase : TEXCOORD4;
                float2 uvNormal : TEXCOORD5;

                half fogFactor : TEXCOORD6;
            };

            Varyings Vert(Attributes IN)
            {
                Varyings OUT;

                VertexPositionInputs positionInputs =
                    GetVertexPositionInputs(IN.positionOS.xyz);

                VertexNormalInputs normalInputs =
                    GetVertexNormalInputs(
                        IN.normalOS,
                        IN.tangentOS
                    );

                OUT.positionCS = positionInputs.positionCS;
                OUT.positionWS = positionInputs.positionWS;

                OUT.normalWS = normalInputs.normalWS;
                OUT.tangentWS = normalInputs.tangentWS;
                OUT.bitangentWS = normalInputs.bitangentWS;

                OUT.uvBase = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.uvNormal = TRANSFORM_TEX(IN.uv, _NormalMap);

                OUT.fogFactor =
                    ComputeFogFactor(positionInputs.positionCS.z);

                return OUT;
            }

            half4 Frag(Varyings IN) : SV_Target
            {
                // BASE TEXTURE
                half4 baseSample = SAMPLE_TEXTURE2D(
                    _BaseMap,
                    sampler_BaseMap,
                    IN.uvBase
                );

                half3 albedo = baseSample.rgb * _BaseColor.rgb;

                // NORMAL MAP
                half4 normalSample = SAMPLE_TEXTURE2D(
                    _NormalMap,
                    sampler_NormalMap,
                    IN.uvNormal
                );

                half3 normalTS = UnpackNormalScale(
                    normalSample,
                    _NormalScale
                );

                half3 normalWS = normalize(
                    IN.tangentWS * normalTS.x +
                    IN.bitangentWS * normalTS.y +
                    IN.normalWS * normalTS.z
                );

                // UNLIT COLOR
                // Không chịu ảnh hưởng ánh sáng
                half3 unlitColor = albedo;

                // AMBIENT LIGHT
                half3 ambient =
                    SampleSH(normalWS) * _AmbientStrength;

                // MAIN LIGHT
                float4 shadowCoord =
                    TransformWorldToShadowCoord(IN.positionWS);

                Light mainLight = GetMainLight(shadowCoord);

                half NdotL = saturate(
                    dot(normalWS, mainLight.direction)
                );

                half attenuation =
                    mainLight.distanceAttenuation *
                    mainLight.shadowAttenuation;

                half3 directLight =
                    mainLight.color *
                    NdotL *
                    attenuation;

                // LIT COLOR
                half3 litColor =
                    albedo * (ambient + directLight);

                // LIGHT INFLUENCE CONTROL
                // 0 = Unlit
                // 1 = Full Lighting
                half3 finalColor = lerp(
                    unlitColor,
                    litColor,
                    _LightInfluence
                );

                // FOG
                finalColor = MixFog(
                    finalColor,
                    IN.fogFactor
                );

                return half4(finalColor, baseSample.a);
            }

            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }

    FallBack Off
}
