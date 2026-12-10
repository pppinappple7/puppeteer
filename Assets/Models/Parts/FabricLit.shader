
Shader "Puppeteer/Fabric Lit"
{
    Properties
    {
        [MainTexture] _BaseMap("Base Map", 2D) = "gray" {}
        [MainColor] _BaseColor("Fabric Color", Color) = (1,1,1,1)

        [Normal] _BumpMap("Normal Map", 2D) = "bump" {}
        _BumpScale("Normal Strength", Range(0,2)) = 1

        _Metallic("Metallic", Range(0,1)) = 0
        _Smoothness("Smoothness", Range(0,1)) = 0.5

        _TextureInfluence("Texture Influence", Range(0,1)) = 1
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
            Tags
            {
                "LightMode" = "UniversalForwardOnly"
            }

            HLSLPROGRAM

            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag

            #pragma multi_compile_instancing
#pragma multi_compile_fog

#pragma multi_compile _ _MAIN_LIGHT_SHADOWS
#pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
#pragma multi_compile _ _MAIN_LIGHT_SHADOWS_SCREEN

#pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
#pragma multi_compile _ _CLUSTER_LIGHT_LOOP
#pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
#pragma multi_compile_fragment _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            TEXTURE2D(_BumpMap);
            SAMPLER(sampler_BumpMap);

            CBUFFER_START(UnityPerMaterial)

                float4 _BaseMap_ST;
                float4 _BaseColor;

                float4 _BumpMap_ST;
                float _BumpScale;

                half _Metallic;
                half _Smoothness;
                half _TextureInfluence;

            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
                float2 uv : TEXCOORD0;

                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 normalUV : TEXCOORD1;

                float3 positionWS : TEXCOORD2;
                half3 normalWS : TEXCOORD3;
                half4 tangentWS : TEXCOORD4;

                half fogFactor : TEXCOORD5;
                half3 vertexLighting : TEXCOORD6;

                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            half3 SoftLight(half3 baseColor, half mask)
            {
                half3 blend = mask.xxx;

                half3 darkResult =
                    2.0 * baseColor * blend +
                    baseColor * baseColor * (1.0 - 2.0 * blend);

                half3 lightResult =
                    sqrt(max(baseColor, 0.0)) * (2.0 * blend - 1.0) +
                    2.0 * baseColor * (1.0 - blend);

                return lerp(
                    darkResult,
                    lightResult,
                    step(0.5, blend)
                );
            }

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;

                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);

                VertexPositionInputs positionInputs =
                    GetVertexPositionInputs(input.positionOS.xyz);

                VertexNormalInputs normalInputs =
                    GetVertexNormalInputs(input.normalOS, input.tangentOS);

                output.positionCS = positionInputs.positionCS;
                output.positionWS = positionInputs.positionWS;

                output.normalWS = normalInputs.normalWS;

                output.tangentWS = half4(
                    normalInputs.tangentWS,
                    input.tangentOS.w * GetOddNegativeScale()
                );

                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.normalUV = TRANSFORM_TEX(input.uv, _BumpMap);

                output.fogFactor = ComputeFogFactor(positionInputs.positionCS.z);

                output.vertexLighting = VertexLighting(
                    positionInputs.positionWS,
                    normalInputs.normalWS
                );

                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);

                half4 baseSample = SAMPLE_TEXTURE2D(
                    _BaseMap,
                    sampler_BaseMap,
                    input.uv
                );

                half luminance = dot(
                    baseSample.rgb,
                    half3(0.2126, 0.7152, 0.0722)
                );

                half3 fabricColor = _BaseColor.rgb;

                half3 texturedColor = SoftLight(
                    fabricColor,
                    luminance
                );

                half3 finalAlbedo = lerp(
                    fabricColor,
                    texturedColor,
                    _TextureInfluence
                );

                SurfaceData surfaceData = (SurfaceData)0;

                surfaceData.albedo = finalAlbedo;
                surfaceData.metallic = _Metallic;
                surfaceData.specular = 0;
                surfaceData.smoothness = _Smoothness;

                half3 normalTS = UnpackNormalScale(
                    SAMPLE_TEXTURE2D(
                        _BumpMap,
                        sampler_BumpMap,
                        input.normalUV
                    ),
                    _BumpScale
                );

                surfaceData.normalTS = normalTS;
                surfaceData.emission = 0;
                surfaceData.occlusion = 1;
                surfaceData.alpha = baseSample.a * _BaseColor.a;

                surfaceData.clearCoatMask = 0;
                surfaceData.clearCoatSmoothness = 0;

                InputData inputData = (InputData)0;

                inputData.positionWS = input.positionWS;

                half3 bitangentWS = cross(
                    input.normalWS,
                    input.tangentWS.xyz
                ) * input.tangentWS.w;

                half3x3 tangentToWorld = half3x3(
                    input.tangentWS.xyz,
                    bitangentWS,
                    input.normalWS
                );

                inputData.normalWS = NormalizeNormalPerPixel(
                    TransformTangentToWorld(
                        surfaceData.normalTS,
                        tangentToWorld
                    )
                );

                inputData.viewDirectionWS =
                    GetWorldSpaceNormalizeViewDir(input.positionWS);

                inputData.shadowCoord =
                    TransformWorldToShadowCoord(input.positionWS);

                inputData.fogCoord = input.fogFactor;
                inputData.vertexLighting = input.vertexLighting;
                inputData.bakedGI = SampleSH(inputData.normalWS);

                inputData.normalizedScreenSpaceUV =
                    GetNormalizedScreenSpaceUV(input.positionCS);

                inputData.shadowMask = half4(1, 1, 1, 1);

                half4 color = UniversalFragmentPBR(
                    inputData,
                    surfaceData
                );

                color.rgb = MixFog(color.rgb, inputData.fogCoord);

                return color;
            }

            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }

    FallBack Off
}
