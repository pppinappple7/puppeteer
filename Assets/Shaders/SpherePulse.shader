
Shader "Custom/SpherePulse"
{
    Properties
    {
        _Frequency ("Pulse Speed", Range(0.1, 10)) = 2
        _Waves ("Wave Count", Range(1, 30)) = 5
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
            Tags { "LightMode" = "UniversalForward" }

            Cull Back
            ZWrite On

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Frequency;
                float _Waves;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float height : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);

                output.height = input.positionOS.y;

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float wave = input.height * _Waves
                           - _Time.y * _Frequency;

                float color = step(0, sin(wave));

                return half4(color, color, color, 1);
            }

            ENDHLSL
        }
    }
}
