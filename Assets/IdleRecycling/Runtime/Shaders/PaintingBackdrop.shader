// The painting the player chose, behind the stage (IR.15d): one unlit quad at the far plane, fogless, written to the depth
// buffer so the lot and the hills in front of it hide what they cover and only the sky's place shows the painting.
Shader "JungleDegree/IdleRecycling/PaintingBackdrop"
{
    Properties
    {
        [MainTexture] _BaseMap("Painting", 2D) = "black" {}
        _Cover("Cover (offset xy, scale zw)", Vector) = (0, 0, 1, 1)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry+10" }

        Pass
        {
            Name "Backdrop"
            ZWrite On
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _Cover;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv * _Cover.zw + _Cover.xy;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                return half4(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb, 1.0h);
            }
            ENDHLSL
        }
    }
}
